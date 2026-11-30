# Frontend React: dữ liệu từ API trở thành giao diện thế nào?

[Mục lục](../../README.md)

<!-- project-walkthrough:start -->
## Vì sao đổi ngày nhanh không nên hiện lại lịch của ngày cũ?

Màn hình React thường có bốn trạng thái: dữ liệu, đang tải, lỗi, và hành động tải lại. Dự án gom cơ chế này vào hook `useGatewayResource`. Một hook ở đây là hàm tái sử dụng trạng thái và vòng đời của React; nó không phải API backend.

Code quyết định response nào được cập nhật màn hình:

**Code thật:** [useGatewayResource.ts — dòng 7](<../../../src/Web/TutorMatching.Web/src/api/useGatewayResource.ts>)

```typescript
const generation = useRef(0);
const reload = useCallback(async () => {
  const request = ++generation.current;
  setLoading(true);
  try {
    const result = await loader();
    if (request !== generation.current) return;
    setData(result); setError(undefined);
  } catch (reason) {if (request === generation.current) setError(reason);}
  finally {if (request === generation.current) setLoading(false);}
}, [loader]);
useEffect(() => {void reload();return () => {generation.current++;};}, [reload]);
return {data, loading, error, reload, setData};
```

Giả sử yêu cầu A tải thứ Hai chậm. Người dùng chuyển sang thứ Ba tạo yêu cầu B. `++generation.current` cho B số mới. Khi A trả muộn, `request !== generation.current` khiến kết quả A bị bỏ. Nếu không kiểm tra, màn hình đang chọn thứ Ba có thể bị response thứ Hai ghi đè. Cơ chế này bỏ kết quả cũ; không có nghĩa request mạng A thực sự đã bị hủy.

`setData` đưa dữ liệu vào state và React vẽ lại. `setLoading` điều khiển thông báo đang tải. Khối catch/finally cũng so generation để lỗi của A không làm B hiện lỗi hoặc tắt loading sai thời điểm. Cleanup tăng generation khi loader thay đổi hoặc component rời màn hình.

Từ nút tới server có ba tầng rõ ràng: component trong features xử lý thao tác và hiển thị → [GatewayClient.ts](<../../../src/Web/TutorMatching.Web/src/api/GatewayClient.ts>) tạo HTTP, đính kèm phiên, refresh và đọc lỗi → endpoint backend xác thực và ghi dữ liệu. Tắt nút khi submitting giúp người dùng không bấm dồn; server vẫn cần chống trùng vì client có thể gửi lại do mạng hoặc nhiều tab.

Ví dụ Settings ở [AccountSettingsPanel.tsx](<../../../src/Web/TutorMatching.Web/src/shared/AccountSettingsPanel.tsx>) cho phép sửa bản state cục bộ trước khi Save. Sau Save thành công, response server cập nhật bản dữ liệu và version dùng cho lần sửa sau. Bật một công tắc trên màn hình chưa tự chứng minh database đã đổi. Ngược lại, màn hình booking chỉ chuyển sang confirmed sau khi lời gọi confirm hoàn tất. Hai màn hình dùng cùng React nhưng có thời điểm ghi dữ liệu khác nhau.
<!-- project-walkthrough:end -->

## Cấu trúc giao diện

`src/Web/TutorMatching.Web/src` gồm `app`, `features`, `shared`, `api`, `design-system` và test helpers. `main.tsx` là điểm khởi động; `App.tsx` tạo route và layout. Feature auth/student/tutor chứa màn hình theo vai trò; shared chứa lịch, messages, notifications, settings và các thành phần dùng ở nhiều màn.

**Component** là đơn vị giao diện nhận input gọi là props, giữ state khi cần và render nội dung. Ví dụ BookingDetailsPanel nhận booking để hiển thị; MessagesScreen giữ conversation đang chọn và danh sách message.

## State và effect

State là dữ liệu khiến UI cần render lại khi thay đổi: đang loading, lỗi, dữ liệu mới hoặc tab đang chọn. Effect là chỗ đồng bộ với bên ngoài như gọi API hoặc đặt timer polling.

Khi người dùng chuyển từ Tutor A sang B, request A có thể trả chậm hơn B. Nếu không kiểm, màn B sẽ bị dữ liệu A ghi đè. `useGatewayResource` dùng biến generation: mỗi lần tải có số thứ tự, chỉ response của thế hệ hiện hành được cập nhật state. Cleanup tăng generation để response cũ bị bỏ qua.

Đây là chống race ở giao diện, khác race ghi database. Nó không ngăn request server chạy tiếp, chỉ ngăn response cũ làm UI sai.

## Routing và app shell

React Router điều hướng SPA mà không tải lại toàn bộ trang cho mọi click. `PersistentAppLayout` giữ shell chung, route con thay nội dung. Nhờ vậy sidebar/topbar không phải remount hết khi đổi màn.

`ProtectedRoute` đọc session/role, chuyển người chưa đăng nhập sang sign-in và chuyển role sai về dashboard đúng. `ProfileCompletionGate` kiểm profile Tutor. Student được đi tiếp và backend có bootstrap hồ sơ.

`VITE_DISABLE_AUTH_GUARD` phục vụ bypass frontend trong môi trường phù hợp; nó không tắt policy backend. Không được dựa vào guard để bảo vệ dữ liệu.

## GatewayClient là một nơi tập trung gọi API

Màn hình gọi phương thức có nghĩa như `confirmBooking`, `listMyCourses`, `sendMessage`. GatewayClient dựng URL, JSON, Authorization, xử lý lỗi và refresh. Nhờ đó mỗi màn không tự viết lại logic token.

TypeScript type Booking/Course/AuthSession cho biết hình dạng frontend mong đợi. Tuy nhiên `response.json() as T` là ép kiểu tại compile time, không runtime validation. Nếu server đổi field sai contract, UI vẫn có thể hỏng dù TypeScript build thành công.

## Luồng đăng nhập

Client gửi email/password, nhận token pair và lưu theo lựa chọn persistent. Nó gọi `/users/me` lấy role/email/name đáng tin từ server, rồi cập nhật session. Nếu bước đọc current user lỗi, session bị xóa để không giữ phiên UI chưa hoàn tất.

Remember me chọn localStorage; mặc định dùng sessionStorage. Cả hai đều có thể bị JavaScript cùng origin đọc. Session storage không phải storage bảo mật chống XSS.

## Refresh tự động

Request có authentication gặp 401 thì GatewayClient thử refresh một lần, sau đó gửi lại request gốc với token mới. `refreshInFlight` gom các request đồng thời trong cùng client instance về một Promise refresh.

Nếu không gom, ba request cùng bị 401 có thể cùng dùng refresh cũ; cơ chế rotation backend sẽ coi các lần sau là replay và thu hồi family. Gom trong một instance giảm lỗi đó, nhưng nhiều browser tab vẫn có thể cạnh tranh vì Promise không được chia sẻ xuyên tab.

## Retry không phải cứ lỗi là gửi lại

`resilientFetch` có tối đa 3 attempt, timeout mỗi attempt mặc định 5 giây, budget 12 giây, backoff tăng và jitter. Nó đọc cả response body trong vùng timeout vì server có thể đã gửi status nhưng kết nối đứt lúc body chưa đủ.

Nó chỉ retry khi operation được caller đánh dấu repeatable và gặp lỗi mạng hoặc 408/429/502/503/504. Retry-After được tôn trọng trong ngân sách thời gian. 409 validation/conflict không thuộc nhóm retry tự động.

GatewayClient whitelist GET/HEAD và một số mutation có cách lặp an toàn: confirm cùng hold/proof, enrollment cùng course/student, cancel booking, mark read, withdraw. Register, tạo hold, profile write không được tự retry đại trà. Luồng chờ email có timeout riêng 25 giây và một attempt.

Giới hạn budget áp dụng lập lịch timeout/retry phía client; không có nghĩa server đã commit sẽ bị rollback khi trình duyệt timeout.

## Loading, empty, error, partial

Loading là chưa biết kết quả; empty là biết thành công nhưng không có item; error là không lấy được kết quả; partial là một số nguồn dữ liệu thành công, số khác lỗi. Trộn cả bốn thành “không có dữ liệu” sẽ làm người dùng hiểu sai.

Ví dụ booking list vẫn có booking nhưng Tutor profile không tải được: giữ giờ và booking thật, tên có thể thiếu. Notification list gọi nhiều nguồn bằng Promise.allSettled, báo partial nếu một nguồn thất bại; chỉ khi mọi nguồn thất bại mới ném lỗi chung.

## Lịch và timezone

Frontend kết hợp booking 1–1 với course sessions để hiển thị lịch học/dạy. Trạng thái “sắp tới/đã qua” có thể tính từ thời gian. Không vì UI có nhãn kết thúc mà suy backend BookingStatus có Completed.

Khi người dùng chọn ngày/giờ, dữ liệu API cần UTC. Hiển thị theo timezone là phép biến đổi cho người đọc, không chỉnh sửa thời điểm thực của buổi học. Hai người ở hai timezone phải vẫn đang nói về cùng một instant.

## Design system và CSS

`tokens.css` đặt giá trị nền như màu, khoảng cách, typography; Button/TextField/Select/Surface/StatusBadge dùng lại trên nhiều màn. Điều này giảm lỗi mỗi màn có một kiểu control khác nhau.

CSS feature quản lý bố cục riêng, trong khi shell/shared CSS phục vụ phần chung. Commit căn cứ có sửa layout Tutor profile để availability dài không kéo giãn vùng hồ sơ ngoài ý muốn. Đây là lỗi bố cục; không thay đổi thuật toán availability backend.

## Avatar pipeline

`prepareAvatar` kiểm MIME loại image và file tối đa 10 MB phía browser, decode ảnh, co cạnh dài nhất về tối đa 1024, xuất WebP rồi fallback JPEG nếu chuỗi quá dài. Cuối cùng revoke object URL để tránh giữ tài nguyên không cần thiết.

Việc giảm ảnh trước gửi giúp payload nhỏ, nhưng không thay server validation. Backend Student/Tutor có giới hạn khác nhau như chương bảo mật đã nêu.

## Vì sao Vite và Nginx đều có proxy?

Trong phát triển, Vite phục vụ JS và chuyển `/api` tới Gateway local. Khi đóng container, Nginx phục vụ bundle đã build và cũng chuyển `/api`. Frontend dùng cùng đường dẫn tương đối thay vì hard-code địa chỉ năm service.

Nginx fallback về `index.html` để truy cập trực tiếp `/student/dashboard` vẫn tải SPA, sau đó React Router chọn màn. Nếu không có fallback, refresh một route con có thể nhận 404 từ server tĩnh.
