# Nhắn tin riêng: thành viên, thứ tự, unread và chống gửi trùng

[Mục lục](../../README.md)

<!-- project-walkthrough:start -->
## Gửi một tin nhắn rồi mất mạng: vì sao có khóa gửi lại?

Học viên mở Message tutor từ hồ sơ. Màn hình tạo/lấy conversation và dùng ID hội thoại để tải tin. Khi bấm Send, code chạy:

**Code thật:** [MessagesScreen.tsx — dòng 76](<../../../src/Web/TutorMatching.Web/src/shared/MessagesScreen.tsx>)

```tsx
async function send(event?:FormEvent){
 event?.preventDefault();const body=draft.trim(),selected=id;
 if(!body||body.length>2000||sending||!thread||threadLoading)return;
 const key=pending.current?.id===id&&pending.current.body===body?pending.current.key:crypto.randomUUID();pending.current={id,body,key};setSending(true);setSendError('');
 try{
  const message=await gatewayClient.sendMessage(id,body,key);
  setDrafts(current=>({...current,[selected]:current[selected]?.trim()===body?'':current[selected]}));pending.current=undefined;
  if(activeId.current===selected){setMessages(current=>mergeMessages(current,[message]));atBottom.current=true;requestAnimationFrame(()=>tail.current?.scrollIntoView({block:'nearest'}));}
  window.dispatchEvent(new Event('messages-updated'));
 }catch(error){if(activeId.current===selected)setSendError(errorText(error));}finally{setSending(false);}
}
```

`body=draft.trim()` bỏ khoảng trắng thừa. `selected=id` nhớ hội thoại tại lúc gửi, vì người dùng có thể chuyển hội thoại trong khi chờ. `pending.current` giữ body cùng khóa ngẫu nhiên: cùng hội thoại và cùng nội dung gửi lại thì dùng khóa cũ; nội dung khác được khóa mới.

Ví dụ Lan gửi “Em muốn học tối thứ Ba”. Server lưu thành công nhưng response bị mất. Giao diện giữ bản nháp và khóa pending. Lan bấm lại: backend nhận cùng khóa và nội dung sẽ trả tin cũ thay vì thêm bản thứ hai. Nếu cùng khóa bị dùng cho nội dung khác, backend trả xung đột. Đây là ứng dụng cụ thể của idempotency, không phải bỏ mọi tin nhắn có chữ giống nhau.

Backend thực hiện membership và chống trùng tại [ConversationEndpoints.cs](<../../../src/Services/Notification/TutorMatching.Notification.Api/Messaging/Api/ConversationEndpoints.cs>). Chỉ có vai trò Student/Tutor chưa đủ để đọc bất kỳ conversation nào: phải là một trong hai thành viên. Giới hạn độ dài phía frontend hỗ trợ trải nghiệm; backend vẫn phải kiểm tra riêng.

Tin mới được lấy bằng polling khoảng 3 giây khi tab hiện; inbox khoảng 8 giây. `after:lastId` chỉ xin phần sau tin cuối đang có; `before` dùng tải tin cũ. Đây chưa phải luồng WebSocket đẩy tin tức thì. `mergeMessages` ghép theo ID nên response polling và response Send cùng chứa một tin vẫn chỉ hiện một lần. Trạng thái đọc chỉ được cập nhật khi tab hiện và người dùng đang ở cuối luồng, tránh tự đánh dấu đã đọc khi họ đang xem tin cũ.
<!-- project-walkthrough:end -->

## Vì sao vẫn là năm service?

Messaging được thêm vào Notification Service với hai bảng `conversations`, `chat_messages`. Một conversation là quan hệ riêng giữa một Student và một Tutor; message là nội dung trong conversation đó.

Đây là chat văn bản có lưu lịch sử và polling, không phải một broker queue để người dùng đọc trực tiếp. RabbitMQ xử lý booking events; chat hiện được ghi trực tiếp Notification DB qua HTTP endpoint.

## Mở hội thoại

Student gửi Tutor profile ID. Server lấy Student User ID từ token, kiểm account Student còn active, gọi Tutor internal contact để lấy đúng Tutor User ID và tên, rồi kiểm account/visibility Tutor khi tạo mới.

Client không được tự chọn một Student ID khác trong body. Unique index `(StudentUserId, TutorUserId)` giữ một conversation cho cùng cặp người. Nếu hai request tạo đồng thời, request gặp unique violation đọc lại conversation đã được tạo.

Nếu đã có conversation, code trả lại nó trước một số kiểm trạng thái Tutor ở bước tạo mới. Vì vậy không nên suy rằng đổi ProfileVisible sẽ tự đóng tất cả hội thoại cũ.

## Membership — ai được đọc/gửi?

Mọi truy vấn dùng điều kiện người gọi là StudentUserId hoặc TutorUserId của conversation. Người ngoài được 404. Có role Student thôi chưa đủ: Lan không được đọc hội thoại của Huy dù cả hai đều Student.

Đây là object-level authorization, một lớp bảo vệ quan trọng hơn việc ID khó đoán. Role trả lời “loại người dùng nào”, membership trả lời “có thuộc cuộc trò chuyện cụ thể này không”.

## Gửi message và khóa chống duplicate

Body sau trim phải dài 1–2000 ký tự, không chứa ký tự NUL, `clientMessageId` phải khác Guid.Empty. Sender lấy từ token, timestamp do server tạo.

ClientMessageId nhận diện **một ý định gửi**. Ví dụ Lan bấm gửi “Em chào thầy” với key K. Nếu mạng mất phản hồi, lần thử lại vẫn dùng K. Server thấy cùng conversation/sender/K và cùng text thì trả message cũ. Nếu K bị dùng với text khác, server trả 409 thay vì âm thầm đổi nội dung.

Đó là idempotency cụ thể cho chat. Backend hỗ trợ lặp an toàn nhưng không có nghĩa `resilientFetch` tự retry mọi send chat: request client hiện không whitelist POST message; UI có xử lý trạng thái gửi/thử lại riêng.

## Vì sao khóa conversation trước khi insert?

Message ID là số tăng dần. Nếu hai transaction lấy ID 100 và 101 nhưng commit ngược nhau, client dùng cursor `after=101` có thể bỏ qua message 100 xuất hiện muộn.

Code lấy `FOR UPDATE` trên conversation trước khi thêm message, làm các writer cùng conversation xếp thứ tự. Unique key còn bảo vệ clientMessageId. Không phải mọi chat toàn hệ thống phải nối đuôi nhau: khóa theo từng conversation, khác khóa schedule toàn cục.

## Cursor pagination

GET messages nhận `before` hoặc `after`, không được gửi cả hai. Server đọc tối đa 51 hàng để biết còn trang nữa, trả tối đa 50. `before` dùng tải lịch sử, `after` dùng lấy message mới.

Ví dụ đang có message cuối ID 120, client hỏi `after=120` để nhận những hàng mới hơn. Khi kéo lên trên và message đầu hiện là 80, client hỏi `before=80`. Cách này ổn định hơn offset khi tin mới liên tục được thêm.

ID có thể không liên tiếp vì sequence/database rollback; không được coi thiếu số 121 là bằng chứng mất tin.

## Read cursor và số chưa đọc

Conversation giữ `StudentReadThrough` và `TutorReadThrough`. Mỗi người lưu ID message cuối đã đọc. Unread là message từ người kia có ID lớn hơn read cursor của mình.

Khi đánh dấu đọc, server kiểm message thuộc conversation và chỉ cập nhật nếu cursor mới lớn hơn cũ. Một request cũ đến trễ không làm cursor chạy lùi, tránh chuyện tin đã đọc lại thành chưa đọc.

Frontend còn kiểm tab có visible và người dùng đang ở cuối danh sách trước khi mark read. Tải message nền không đồng nghĩa mắt người dùng đã nhìn thấy nó.

## Polling thay vì WebSocket

Khi mở hội thoại, UI poll khoảng 3 giây; danh sách hội thoại refresh khoảng 8 giây. Polling nghĩa là client hỏi định kỳ “có tin mới chưa?”. WebSocket là giữ kênh hai chiều để server có thể đẩy dữ liệu; chưa được triển khai ở luồng này.

Polling đơn giản nhưng tăng số request và độ trễ nhìn thấy tin. Nếu nhiều người online, cần cân nhắc nhịp poll, tab visibility, tải database và khả năng chuyển sang cơ chế push. Không nên gọi tính năng này là realtime WebSocket chỉ vì UI tự cập nhật.

## Các lớp giới hạn

Endpoint tạo/gửi có rate limit 60 request/phút theo `sub` (fallback IP). Giới hạn này nằm trong RAM mỗi instance, không phải bộ đếm phân tán chung. Nội dung hiển thị dạng text React; không có rich HTML message, file attachment hoặc end-to-end encryption trong code này.

Nguồn: `ConversationEndpoints.cs`, `Conversation.cs`, `NotificationDbContext.cs`, `MessagesScreen.tsx`, collection `TutorMatching Messaging`.
