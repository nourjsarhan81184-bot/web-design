
// المساقات والمحاضرون
const courses = {
    "التسويق": ["زين محمد", "زيد محمد"],
    "البرمجة": ["محمد أحمد", "مؤمن محمد", "أيمن محمد", "ياسر أحمد", "محمود محمد"],
    "تصميم وإدارة مواقع الإنترنت": ["محمد أحمد", "مؤمن محمد", "أيمن محمد", "ياسر أحمد", "محمود محمد"],
    "تجربة المستخدم": ["محمد أحمد", "مؤمن محمد", "أيمن محمد", "ياسر أحمد", "محمود محمد"]
};

// أيام المناقشة
const days = ["السبت", "الاثنين", "الخميس"];

// إعدادات الدوام
const workStart = 8 * 60;
const workEnd = 15 * 60;
const breakStart = 11 * 60;
const breakEnd = 12 * 60;
const slotDuration = 20;

// عناصر الصفحة
const courseSelect = document.getElementById("courseSelect");
const lecturerSelect = document.getElementById("lecturerSelect");
const daySelect = document.getElementById("daySelect");
const showTimesBtn = document.getElementById("showTimesBtn");
const timeSlots = document.getElementById("timeSlots");
const studentFormSection = document.getElementById("studentFormSection");
const bookingForm = document.getElementById("bookingForm");
const message = document.getElementById("message");

// بيانات الحجوزات
let bookings = [];

try {
    const savedBookings = JSON.parse(localStorage.getItem("bookings"));
    bookings = Array.isArray(savedBookings) ? savedBookings : [];
} catch (error) {
    bookings = [];
}

let selectedTime = null;

// تحويل الدقائق إلى وقت
function formatTime(minutes) {
    const hours = Math.floor(minutes / 60);
    const mins = minutes % 60;

    return String(hours).padStart(2, "0") + ":" +
           String(mins).padStart(2, "0");
}

// إنشاء المساقات
for (const course in courses) {
    const option = document.createElement("option");

    option.value = course;
    option.textContent = course;

    courseSelect.appendChild(option);
}

// مسح رسائل الخطأ
function clearErrors() {
    document.getElementById("nameError").textContent = "";
    document.getElementById("idError").textContent = "";
    document.getElementById("emailError").textContent = "";
    document.getElementById("titleError").textContent = "";
}

// إخفاء نموذج الطالب
function hideStudentForm() {
    studentFormSection.hidden = true;
    bookingForm.reset();
    clearErrors();
}

// مسح المواعيد والاختيار السابق
function clearTimes() {
    timeSlots.innerHTML = "";
    selectedTime = null;
}

// اختيار المساق
courseSelect.addEventListener("change", function () {
    lecturerSelect.innerHTML =
        '<option value="">اختاري المحاضر</option>';

    daySelect.innerHTML =
        '<option value="">اختاري اليوم</option>';

    lecturerSelect.disabled = true;
    daySelect.disabled = true;

    clearTimes();
    hideStudentForm();

    message.textContent = "";

    if (courseSelect.value !== "") {
        courses[courseSelect.value].forEach(function (lecturer) {
            const option = document.createElement("option");

            option.value = lecturer;
            option.textContent = lecturer;

            lecturerSelect.appendChild(option);
        });

        lecturerSelect.disabled = false;
    }
});

// اختيار المحاضر
lecturerSelect.addEventListener("change", function () {
    daySelect.innerHTML =
        '<option value="">اختاري اليوم</option>';

    daySelect.disabled = true;

    clearTimes();
    hideStudentForm();

    message.textContent = "";

    if (lecturerSelect.value !== "") {
        days.forEach(function (day) {
            const option = document.createElement("option");

            option.value = day;
            option.textContent = day;

            daySelect.appendChild(option);
        });

        daySelect.disabled = false;
    }
});

// اختيار اليوم
daySelect.addEventListener("change", function () {
    clearTimes();
    hideStudentForm();

    message.textContent = "";
});

// إنشاء الفترات الزمنية
function generateTimes() {
    const times = [];

    for (
        let minutes = workStart;
        minutes + slotDuration <= workEnd;
        minutes += slotDuration
    ) {
        const slotEnd = minutes + slotDuration;

        // استثناء الفترات التي تتداخل مع الاستراحة
        if (
            minutes < breakEnd &&
            slotEnd > breakStart
        ) {
            continue;
        }

        times.push({
            start: formatTime(minutes),
            end: formatTime(slotEnd),
            time: formatTime(minutes)
        });
    }

    return times;
}

// عرض المواعيد
showTimesBtn.addEventListener("click", function () {
    if (
        !courseSelect.value ||
        !lecturerSelect.value ||
        !daySelect.value
    ) {
        message.textContent =
            "يرجى اختيار المساق والمحاضر واليوم.";

        message.style.color = "red";
        return;
    }

    message.textContent = "";

    hideStudentForm();

    displayTimes();
});

// عرض الفترات المتاحة والمحجوزة
function displayTimes() {
    timeSlots.innerHTML = "";
    selectedTime = null;

    const times = generateTimes();

    times.forEach(function (slot) {

        // عرض الاستراحة
        if (slot.start === "12:00") {
            const breakDiv = document.createElement("div");

            breakDiv.className = "break-time";
            breakDiv.textContent =
                "استراحة من 11:00 إلى 12:00";

            timeSlots.appendChild(breakDiv);
        }

        // التحقق من حجز الفترة
        const isBooked = bookings.some(function (booking) {
            return booking.lecturer === lecturerSelect.value &&
                   booking.day === daySelect.value &&
                   booking.time === slot.time;
        });

        const button = document.createElement("button");

        button.type = "button";
        button.textContent = slot.start + " - " + slot.end;

        if (isBooked) {
            button.className = "booked";
            button.disabled = true;
            button.textContent += " (محجوز)";
        } else {
            button.className = "time-slot";

            button.addEventListener("click", function () {
                selectedTime = slot.time;

                studentFormSection.hidden = false;

                message.textContent = "";

                clearErrors();

                document.querySelectorAll(".time-slot").forEach(
                    function (timeButton) {
                        timeButton.classList.remove("selected");
                    }
                );

                button.classList.add("selected");
            });
        }

        timeSlots.appendChild(button);
    });
}

// التحقق من بيانات الطالب
bookingForm.addEventListener("submit", function (event) {
    event.preventDefault();

    clearErrors();

    message.textContent = "";

    // قراءة البيانات
    const studentName = document.getElementById("studentName")
        .value.trim().replace(/\s+/g, " ");

    const studentId = document.getElementById("studentId")
        .value.trim();

    const studentEmail = document.getElementById("studentEmail")
        .value.trim();

    const projectTitle = document.getElementById("projectTitle")
        .value.trim();

    let valid = true;

    // التحقق من الاسم الكامل
    const namePattern =
        /^[\u0600-\u06FFa-zA-Z]+(?:\s+[\u0600-\u06FFa-zA-Z]+)*$/;

    if (
        studentName.length < 3 ||
        studentName.length > 100 ||
        !namePattern.test(studentName)
    ) {
        document.getElementById("nameError").textContent =
            "الاسم مطلوب، ويجب أن يكون من 3 إلى 100 حرف دون أرقام.";

        valid = false;
    }

    // التحقق من الرقم الجامعي
    if (!/^[0-9]{8}$/.test(studentId)) {
        document.getElementById("idError").textContent =
            "الرقم الجامعي يجب أن يتكون من 8 أرقام فقط.";

        valid = false;
    }

    // التحقق من البريد الإلكتروني
    const emailPattern =
        /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    if (
        studentEmail.length === 0 ||
        studentEmail.length > 100 ||
        !emailPattern.test(studentEmail)
    ) {
        document.getElementById("emailError").textContent =
            "أدخلي بريدًا إلكترونيًا صحيحًا بحد أقصى 100 حرف.";

        valid = false;
    }

    // التحقق من عنوان المشروع
    if (
        projectTitle.length < 5 ||
        projectTitle.length > 100
    ) {
        document.getElementById("titleError").textContent =
            "عنوان المشروع مطلوب، ويجب أن يكون من 5 إلى 100 حرف.";

        valid = false;
    }

    // التحقق من اختيار موعد
    if (!selectedTime) {
        message.textContent =
            "يرجى اختيار موعد متاح أولًا.";

        message.style.color = "red";

        valid = false;
    }

    if (!valid) {
        return;
    }

    // منع الحجز المتكرر
    const conflict = bookings.some(function (booking) {
        return booking.lecturer === lecturerSelect.value &&
               booking.day === daySelect.value &&
               booking.time === selectedTime;
    });

    if (conflict) {
        message.textContent =
            "عذرًا، هذه الفترة محجوزة بالفعل.";

        message.style.color = "red";

        displayTimes();

        return;
    }

    // إنشاء بيانات الحجز
    const newBooking = {
        course: courseSelect.value,
        lecturer: lecturerSelect.value,
        day: daySelect.value,
        time: selectedTime,
        studentName: studentName,
        studentId: studentId,
        studentEmail: studentEmail,
        projectTitle: projectTitle
    };

    // حفظ الحجز
    bookings.push(newBooking);

    try {
        localStorage.setItem(
            "bookings",
            JSON.stringify(bookings)
        );
    } catch (error) {
        bookings.pop();

        message.textContent =
            "تعذر حفظ الحجز. يرجى المحاولة مرة أخرى.";

        message.style.color = "red";

        return;
    }

    // تحديث حالة الفترة
    studentFormSection.hidden = true;

    bookingForm.reset();

    clearErrors();

    displayTimes();

    message.textContent = "تم الحجز بنجاح!";

    message.style.color = "green";
});
