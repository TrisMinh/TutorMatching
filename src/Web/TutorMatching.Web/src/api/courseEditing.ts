export type CourseInput = {
 title:string; image:string; category:string; description:string; capacity:number;
 sessions:Array<{startAtUtc:string;endAtUtc:string}>; version?:number;
};
