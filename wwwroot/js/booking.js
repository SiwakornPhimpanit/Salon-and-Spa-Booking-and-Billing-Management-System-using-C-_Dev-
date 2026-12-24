const bookingTime = document.querySelector('input[name="StartTime"]');
bookingTime?.addEventListener("change", () => {
  const minutes = Number(bookingTime.value.split(":")[1]);
  bookingTime.setCustomValidity(Number.isFinite(minutes) && minutes % 15 !== 0 ? "เลือกเวลาเป็นช่วงละ 15 นาที" : "");
});
