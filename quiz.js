
/**
 * لعبة الاختبار - أساسيات JavaScript
 * الأسبوع 08 - المهمة 02
 */

const questions = [
    {
        question: "ماذا تُرجع العبارة 'typeof null' في JavaScript؟",
        options: ["null", "undefined", "object", "boolean"],
        correctIndex: 2
    },
    {
        question: "أي كلمة محجوزة تُعرّف متغيراً نطاقه داخل الكتلة (block-scoped)؟",
        options: ["var", "let", "function", "global"],
        correctIndex: 1
    },
    {
        question: "ما ناتج: '5' + 3؟",
        options: ["8", "53", "NaN", "خطأ"],
        correctIndex: 1
    },
    {
        question: "أي دالة تضيف عنصراً إلى نهاية المصفوفة؟",
        options: ["unshift()", "push()", "splice()", "concat()"],
        correctIndex: 1
    },
    {
        question: "ماذا يفحص المعامل ===؟",
        options: ["القيمة فقط", "النوع فقط", "القيمة والنوع معاً", "المرجع فقط"],
        correctIndex: 2
    },
    {
        question: "أي مما يلي ليس قيمة falsy في JavaScript؟",
        options: ["0", "\"\"", "null", "\"false\""],
        correctIndex: 3
    },
    {
        question: "ماذا تُرجع arr.filter()؟",
        options: ["قيمة منطقية (boolean)", "عنصراً واحداً", "مصفوفة جديدة", "undefined"],
        correctIndex: 2
    },
    {
        question: "كيف تكتب دالة سهمية (arrow function) تضاعف قيمة x؟",
        options: ["x => x * 2", "x -> x * 2", "function(x) => x * 2", "arrow x: x * 2"],
        correctIndex: 0
    },
    {
        question: "ما ناتج: console.log(typeof [])؟",
        options: ["array", "object", "list", "undefined"],
        correctIndex: 1
    },
    {
        question: "أي حلقة تُنفَّذ مرة واحدة على الأقل حتى لو كان الشرط false؟",
        options: ["for", "while", "do...while", "for...of"],
        correctIndex: 2
    }
];

// عناصر DOM
const quizScreen = document.getElementById("quizScreen");
const resultsScreen = document.getElementById("resultsScreen");
const questionText = document.getElementById("questionText");
const optionsContainer = document.getElementById("optionsContainer");
const optionButtons = optionsContainer.querySelectorAll(".option-btn");
const scoreDisplay = document.getElementById("scoreDisplay");
const progressText = document.getElementById("progressText");
const progressFill = document.getElementById("progressFill");
const feedback = document.getElementById("feedback");
const nextBtn = document.getElementById("nextBtn");
const restartBtn = document.getElementById("restartBtn");
const timerFill = document.getElementById("timerFill");
const timerText = document.getElementById("timerText");
const resultPercentage = document.getElementById("resultPercentage");
const resultDetail = document.getElementById("resultDetail");
const gradeMessage = document.getElementById("gradeMessage");

// متغيرات الحالة
let currentQuestionIndex = 0;
let score = 0;
let answered = false;
let timerInterval = null;
let timeLeft = 15;

const TIME_PER_QUESTION = 15;

// TODO 1: عرض السؤال الحالي
function displayQuestion() {
    const q = questions[currentQuestionIndex];

    questionText.textContent = q.question;

    optionButtons.forEach((button, index) => {
        button.querySelector(".option-text").textContent = q.options[index];

        button.classList.remove("correct", "wrong");
        button.disabled = false;
    });

    progressText.textContent = `السؤال ${currentQuestionIndex + 1} من ${questions.length}`;

    const percentage = ((currentQuestionIndex + 1) / questions.length) * 100;
    progressFill.style.width = percentage + "%";

    feedback.style.display = "none";
    nextBtn.disabled = true;
    answered = false;

    startTimer();
}

// TODO 2: التحقق من الإجابة
function checkAnswer(selectedIndex) {
    if (answered) return;

    answered = true;

    clearInterval(timerInterval);

    const q = questions[currentQuestionIndex];
    const correctIndex = q.correctIndex;

    if (selectedIndex === correctIndex) {
        score++;
        scoreDisplay.textContent = score;

        optionButtons[selectedIndex].classList.add("correct");

        feedback.textContent = "إجابة صحيحة!";
        feedback.className = "feedback correct";

    } else {
        optionButtons[selectedIndex].classList.add("wrong");
        optionButtons[correctIndex].classList.add("correct");

        feedback.textContent =
            "إجابة خاطئة! الإجابة الصحيحة هي: " + q.options[correctIndex];

        feedback.className = "feedback wrong";
    }

    feedback.style.display = "block";

    optionButtons.forEach(button => {
        button.disabled = true;
    });

    nextBtn.disabled = false;
}

// إضافة مستمعات النقر
optionButtons.forEach((button, index) => {
    button.addEventListener("click", () => {
        checkAnswer(index);
    });
});

// TODO 3: الانتقال للسؤال التالي
function nextQuestion() {
    currentQuestionIndex++;

    if (currentQuestionIndex < questions.length) {
        displayQuestion();
    } else {
        showResults();
    }
}

nextBtn.addEventListener("click", nextQuestion);

// TODO 4: عرض النتائج
function showResults() {
    clearInterval(timerInterval);

    quizScreen.style.display = "none";
    resultsScreen.style.display = "block";

    const percentage = Math.round((score / questions.length) * 100);

    resultPercentage.textContent = percentage + "%";

    resultDetail.textContent =
        `أجبت إجابة صحيحة عن ${score} من ${questions.length}`;

    if (percentage >= 80) {
        gradeMessage.textContent = "عمل ممتاز!";
        gradeMessage.className = "grade-message excellent";

    } else if (percentage >= 50) {
        gradeMessage.textContent = "مجهود جيد! استمر في التدريب.";
        gradeMessage.className = "grade-message good";

    } else {
        gradeMessage.textContent = "واصل المذاكرة! ستتحسن بالتأكيد.";
        gradeMessage.className = "grade-message fail";
    }
}

// TODO 5: المؤقت التنازلي
function startTimer() {
    clearInterval(timerInterval);

    timeLeft = TIME_PER_QUESTION;

    timerText.textContent = timeLeft;
    timerFill.style.width = "100%";
    timerFill.classList.remove("warning");

    timerInterval = setInterval(() => {
        timeLeft--;

        timerText.textContent = timeLeft;

        const percentage = (timeLeft / TIME_PER_QUESTION) * 100;
        timerFill.style.width = percentage + "%";

        if (timeLeft <= 5) {
            timerFill.classList.add("warning");
        }

        if (timeLeft <= 0) {
            clearInterval(timerInterval);

            if (!answered) {
                answered = true;

                const q = questions[currentQuestionIndex];

                optionButtons.forEach(button => {
                    button.disabled = true;
                });

                optionButtons[q.correctIndex].classList.add("correct");

                feedback.textContent =
                    "انتهى الوقت! الإجابة الصحيحة هي: " +
                    q.options[q.correctIndex];

                feedback.className = "feedback wrong";
                feedback.style.display = "block";

                nextBtn.disabled = false;
            }
        }
    }, 1000);
}

// إعادة تشغيل اللعبة
function restartQuiz() {
    currentQuestionIndex = 0;
    score = 0;
    answered = false;

    scoreDisplay.textContent = "0";

    resultsScreen.style.display = "none";
    quizScreen.style.display = "block";

    displayQuestion();
}

restartBtn.addEventListener("click", restartQuiz);

// بدء الاختبار
displayQuestion();
