// Kiểu dữ liệu gửi lên backend khi tạo/sửa khóa học và các buổi học.

export type CourseInput = {
 title:string; image:string; category:string; description:string; capacity:number;
 sessions:Array<{startAtUtc:string;endAtUtc:string}>; version?:number;
};
