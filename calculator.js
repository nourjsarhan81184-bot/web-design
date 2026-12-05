
/**
 * آلة حاسبة تفاعلية - الأسبوع 08 - المهمة 01
 */

// TODO 1: عناصر DOM
const currentDisplay = document.getElementById("currentDisplay");
const previousDisplay = document.getElementById("previousDisplay");

const numberButtons = document.querySelectorAll("[data-number]");
const operatorButtons = document.querySelectorAll("[data-operator]");

const clearBtn = document.getElementById("clearBtn");
const backspaceBtn = document.getElementById("backspaceBtn");
const equalsBtn = document.getElementById("equalsBtn");

// TODO 2: متغيرات الحالة
let currentValue = "0";
let previousValue = "";
let operator = null;
let shouldResetDisplay = false;

// TODO 3: أزرار الأرقام
function appendNumber(number) {

    if (shouldResetDisplay) {
        currentValue = "";
        shouldResetDisplay = false;
    }

    if (number === "." && currentValue.includes(".")) {
        return;
    }

    if (currentValue.length >= 12) {
        return;
    }

    if (currentValue === "0" && number !== ".") {
        currentValue = number;
    } else {
        currentValue += number;
    }

    updateDisplay();
}

numberButtons.forEach(button => {
    button.addEventListener("click", () => {
        appendNumber(button.dataset.number);
    });
});

// TODO 4: أزرار العمليات
function chooseOperator(op) {

    if (operator !== null && !shouldResetDisplay) {
        calculate();
    }

    previousValue = currentValue;
    operator = op;
    shouldResetDisplay = true;

    previousDisplay.textContent = previousValue + " " + operator;

    operatorButtons.forEach(button => {
        button.classList.remove("active");
    });

    operatorButtons.forEach(button => {
        if (button.dataset.operator === op) {
            button.classList.add("active");
        }
    });
}

operatorButtons.forEach(button => {
    button.addEventListener("click", () => {
        chooseOperator(button.dataset.operator);
    });
});

// TODO 5: الحساب
function calculate() {

    if (operator === null || previousValue === "") {
        return;
    }

    const prev = parseFloat(previousValue);
    const current = parseFloat(currentValue);

    let result;

    switch (operator) {
        case "+":
            result = prev + current;
            break;

        case "-":
            result = prev - current;
            break;

        case "*":
            result = prev * current;
            break;

        case "/":
            if (current === 0) {
                currentValue = "خطأ";
                previousValue = "";
                operator = null;
                previousDisplay.textContent = "";
                currentDisplay.textContent = currentValue;
                shouldResetDisplay = true;
                return;
            }
            result = prev / current;
            break;

        case "%":
            result = prev % current;
            break;

        default:
            return;
    }

    currentValue = parseFloat(result.toFixed(8)).toString();

    previousValue = "";
    operator = null;
    shouldResetDisplay = true;

    previousDisplay.textContent = "";

    operatorButtons.forEach(button => {
        button.classList.remove("active");
    });

    updateDisplay();
}

// زر يساوي
equalsBtn.addEventListener("click", calculate);

// TODO 6: زر المسح
function clearCalculator() {

    currentValue = "0";
    previousValue = "";
    operator = null;
    shouldResetDisplay = false;

    previousDisplay.textContent = "";

    operatorButtons.forEach(button => {
        button.classList.remove("active");
    });

    updateDisplay();
}

// زر الحذف
function backspace() {

    if (shouldResetDisplay) {
        return;
    }

    currentValue = currentValue.slice(0, -1);

    if (currentValue === "" || currentValue === "-") {
        currentValue = "0";
    }

    updateDisplay();
}

clearBtn.addEventListener("click", clearCalculator);
backspaceBtn.addEventListener("click", backspace);

// TODO 7: لوحة المفاتيح
document.addEventListener("keydown", function(event) {

    const key = event.key;

    if ((key >= "0" && key <= "9") || key === ".") {
        event.preventDefault();
        appendNumber(key);
    }

    else if (["+", "-", "*", "/", "%"].includes(key)) {
        event.preventDefault();
        chooseOperator(key);
    }

    else if (key === "Enter" || key === "=") {
        event.preventDefault();
        calculate();
    }

    else if (key === "Escape") {
        event.preventDefault();
        clearCalculator();
    }

    else if (key === "Backspace") {
        event.preventDefault();
        backspace();
    }

});

// دالة تحديث الشاشة
function updateDisplay() {

    let displayValue = currentValue;

    if (displayValue.length > 12) {
        displayValue = parseFloat(displayValue).toExponential(6);
    }

    currentDisplay.textContent = displayValue;
}

// عرض القيمة عند تشغيل الآلة الحاسبة
updateDisplay();
