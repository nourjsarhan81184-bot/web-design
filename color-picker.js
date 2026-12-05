

/**
 * ============================================
 *  أداة اختيار الألوان التفاعلية
 *  الأسبوع 09 - المهمة 02
 * ============================================
 */

// عناصر DOM
const redSlider = document.getElementById("redSlider");
const greenSlider = document.getElementById("greenSlider");
const blueSlider = document.getElementById("blueSlider");

const redValue = document.getElementById("redValue");
const greenValue = document.getElementById("greenValue");
const blueValue = document.getElementById("blueValue");

const colorPreview = document.getElementById("colorPreview");
const hexInput = document.getElementById("hexInput");
const rgbDisplay = document.getElementById("rgbDisplay");
const copyBtn = document.getElementById("copyBtn");
const applyBtn = document.getElementById("applyBtn");
const resetBtn = document.getElementById("resetBtn");
const presetColors = document.getElementById("presetColors");


// TODO 1: تحديث معاينة اللون
function updateColorFromSliders() {
    const r = parseInt(redSlider.value);
    const g = parseInt(greenSlider.value);
    const b = parseInt(blueSlider.value);

    redValue.textContent = r;
    greenValue.textContent = g;
    blueValue.textContent = b;

    const hex = rgbToHex(r, g, b);

    colorPreview.style.backgroundColor = hex;
    colorPreview.textContent = hex;

    hexInput.value = hex;

    rgbDisplay.textContent = `rgb(${r}, ${g}, ${b})`;

    const brightness = (r * 299 + g * 587 + b * 114) / 1000;

    colorPreview.style.color = brightness > 128 ? "#000000" : "#FFFFFF";
}

// مستمعات أشرطة التمرير
redSlider.addEventListener("input", updateColorFromSliders);
greenSlider.addEventListener("input", updateColorFromSliders);
blueSlider.addEventListener("input", updateColorFromSliders);


// TODO 2: تحويل RGB إلى HEX
function rgbToHex(r, g, b) {
    const red = r.toString(16).padStart(2, "0");
    const green = g.toString(16).padStart(2, "0");
    const blue = b.toString(16).padStart(2, "0");

    return ("#" + red + green + blue).toUpperCase();
}

// تحويل HEX إلى RGB
function hexToRgb(hex) {
    hex = hex.slice(1);

    return {
        r: parseInt(hex.slice(0, 2), 16),
        g: parseInt(hex.slice(2, 4), 16),
        b: parseInt(hex.slice(4, 6), 16)
    };
}


// TODO 3: اختيار لون جاهز
presetColors.addEventListener("click", function(e) {
    if (e.target.classList.contains("preset-color")) {
        const hex = e.target.dataset.color;

        const rgb = hexToRgb(hex);

        redSlider.value = rgb.r;
        greenSlider.value = rgb.g;
        blueSlider.value = rgb.b;

        updateColorFromSliders();

        document.querySelectorAll(".preset-color").forEach(function(color) {
            color.classList.remove("selected");
        });

        e.target.classList.add("selected");
    }
});


// TODO 4: نسخ HEX إلى الحافظة
copyBtn.addEventListener("click", function() {
    const text = hexInput.value;

    navigator.clipboard.writeText(text).then(function() {
        copyBtn.textContent = "تم النسخ!";
        copyBtn.classList.add("copied");

        setTimeout(function() {
            copyBtn.textContent = "نسخ";
            copyBtn.classList.remove("copied");
        }, 2000);
    });
});


// TODO 5: تطبيق اللون على خلفية الصفحة
applyBtn.addEventListener("click", function() {
    document.body.style.backgroundColor = hexInput.value;
});

// إعادة تعيين الخلفية
resetBtn.addEventListener("click", function() {
    document.body.style.backgroundColor = "#0f0f1a";
});


// التعامل مع إدخال HEX
hexInput.addEventListener("input", function() {
    const hex = hexInput.value;

    if (/^#[0-9A-Fa-f]{6}$/.test(hex)) {
        const rgb = hexToRgb(hex);

        redSlider.value = rgb.r;
        greenSlider.value = rgb.g;
        blueSlider.value = rgb.b;

        updateColorFromSliders();
    }
});


// التهيئة
updateColorFromSliders();
