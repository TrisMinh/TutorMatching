// Thành phần nhận diện thương hiệu dùng lại trên giao diện.

import './primitives.css';

export function BrandMark() {
  return (
    <span aria-hidden="true" className="tm-brand-mark">
      <img alt="" src="/assets/figma/student-icon-01.svg" />
      <img alt="" src="/assets/figma/student-icon-03.svg" />
      <img alt="" src="/assets/figma/student-icon-06.svg" />
    </span>
  );
}
