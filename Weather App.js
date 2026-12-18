
/**
 * تطبيق الطقس - Fetch API والتخزين المحلي
 * الأسبوع 10 - المهمة 01
 */

// الإعدادات
const API_KEY = "YOUR_API_KEY_HERE";
const BASE_URL = "https://api.openweathermap.org/data/2.5";
const USE_MOCK_DATA = true;

// عناصر الصفحة
const cityInput = document.getElementById("cityInput");
const searchBtn = document.getElementById("searchBtn");
const errorMessage = document.getElementById("errorMessage");
const loading = document.getElementById("loading");
const weatherCard = document.getElementById("weatherCard");
const forecastSection = document.getElementById("forecastSection");
const forecastRow = document.getElementById("forecastRow");
const recentList = document.getElementById("recentList");

// عناصر عرض الطقس
const cityName = document.getElementById("cityName");
const temperature = document.getElementById("temperature");
const description = document.getElementById("description");
const weatherIcon = document.getElementById("weatherIcon");
const feelsLike = document.getElementById("feelsLike");
const humidity = document.getElementById("humidity");
const windSpeed = document.getElementById("windSpeed");
const pressure = document.getElementById("pressure");

// البيانات التجريبية
const mockWeatherData = {
    "london": {
        name: "London",
        main: { temp: 15, feels_like: 13, humidity: 72, pressure: 1015 },
        weather: [{ description: "غيوم كثيفة", icon: "04d" }],
        wind: { speed: 5.1 }
    },
    "gaza": {
        name: "Gaza",
        main: { temp: 28, feels_like: 30, humidity: 65, pressure: 1010 },
        weather: [{ description: "سماء صافية", icon: "01d" }],
        wind: { speed: 3.2 }
    },
    "tokyo": {
        name: "Tokyo",
        main: { temp: 22, feels_like: 21, humidity: 55, pressure: 1018 },
        weather: [{ description: "غيوم قليلة", icon: "02d" }],
        wind: { speed: 4.0 }
    },
    "paris": {
        name: "Paris",
        main: { temp: 18, feels_like: 17, humidity: 60, pressure: 1020 },
        weather: [{ description: "مطر خفيف", icon: "10d" }],
        wind: { speed: 6.5 }
    },
    "new york": {
        name: "New York",
        main: { temp: 20, feels_like: 19, humidity: 58, pressure: 1012 },
        weather: [{ description: "غائم جزئياً", icon: "03d" }],
        wind: { speed: 7.2 }
    }
};

// توقعات الطقس التجريبية
const mockForecastData = [
    { day: "الاثنين", temp: 22, low: 15, icon: "01d" },
    { day: "الثلاثاء", temp: 20, low: 14, icon: "02d" },
    { day: "الأربعاء", temp: 18, low: 12, icon: "10d" },
    { day: "الخميس", temp: 24, low: 16, icon: "01d" },
    { day: "الجمعة", temp: 21, low: 13, icon: "03d" }
];

// TODO 1: جلب بيانات الطقس
async function getWeather(city) {
    if (USE_MOCK_DATA) {
        const cityData = mockWeatherData[city.toLowerCase()];

        if (!cityData) {
            throw new Error("لم يتم العثور على المدينة");
        }

        await new Promise(r => setTimeout(r, 800));

        return cityData;
    }

    const response = await fetch(
        `${BASE_URL}/weather?q=${encodeURIComponent(city)}&appid=${API_KEY}&units=metric&lang=ar`
    );

    if (response.status === 404) {
        throw new Error("لم يتم العثور على المدينة");
    }

    if (!response.ok) {
        throw new Error("فشل جلب بيانات الطقس");
    }

    return await response.json();
}

// TODO 2: عرض بيانات الطقس
function displayWeather(data) {
    cityName.textContent = data.name;
    temperature.textContent = Math.round(data.main.temp) + "°C";
    description.textContent = data.weather[0].description;

    weatherIcon.src =
        `https://openweathermap.org/img/wn/${data.weather[0].icon}@2x.png`;

    feelsLike.textContent = Math.round(data.main.feels_like) + "°C";
    humidity.textContent = data.main.humidity + "%";
    windSpeed.textContent = data.wind.speed + " m/s";
    pressure.textContent = data.main.pressure + " hPa";

    weatherCard.style.display = "block";
}

// عرض توقعات الأيام الخمسة
async function displayForecast(city) {
    let forecastData;

    if (USE_MOCK_DATA) {
        forecastData = mockForecastData;
    } else {
        const response = await fetch(
            `${BASE_URL}/forecast?q=${encodeURIComponent(city)}&appid=${API_KEY}&units=metric&lang=ar`
        );

        if (!response.ok) {
            throw new Error("فشل جلب توقعات الطقس");
        }

        const data = await response.json();
        const dailyData = {};

        data.list.forEach(item => {
            const date = item.dt_txt.split(" ")[0];

            if (!dailyData[date]) {
                dailyData[date] = item;
            }
        });

        forecastData = Object.values(dailyData).slice(0, 5).map(item => ({
            day: new Date(item.dt_txt).toLocaleDateString("ar"),
            temp: Math.round(item.main.temp_max),
            low: Math.round(item.main.temp_min),
            icon: item.weather[0].icon
        }));
    }

    forecastRow.innerHTML = forecastData.map(item => `
        <div class="forecast-item">
            <div class="day">${item.day}</div>
            <img class="forecast-icon"
                 src="https://openweathermap.org/img/wn/${item.icon}@2x.png"
                 alt="Weather">
            <div class="forecast-temp">${item.temp}°</div>
            <div class="forecast-low">${item.low}°</div>
        </div>
    `).join("");

    forecastSection.style.display = "block";
}

// TODO 3: البحث ومعالجة الأخطاء
async function searchWeather() {
    const city = cityInput.value.trim();

    if (!city) {
        showError("من فضلك اكتب اسم المدينة");
        return;
    }

    showLoading();

    try {
        const data = await getWeather(city);

        displayWeather(data);
        await displayForecast(city);
        saveSearch(city);
        loadRecentSearches();

    } catch (error) {
        showError(error.message);

    } finally {
        hideLoading();
    }
}

// مستمعو الأحداث
searchBtn.addEventListener("click", searchWeather);

cityInput.addEventListener("keydown", function(e) {
    if (e.key === "Enter") {
        searchWeather();
    }
});

// TODO 5: حفظ عمليات البحث
function saveSearch(city) {
    let searches = JSON.parse(
        localStorage.getItem("recentSearches")
    ) || [];

    searches = searches.filter(
        item => item.toLowerCase() !== city.toLowerCase()
    );

    searches.unshift(city);

    searches = searches.slice(0, 8);

    localStorage.setItem(
        "recentSearches",
        JSON.stringify(searches)
    );
}

// تحميل عمليات البحث الأخيرة
function loadRecentSearches() {
    const searches = JSON.parse(
        localStorage.getItem("recentSearches")
    ) || [];

    if (searches.length === 0) {
        recentList.style.display = "none";
        return;
    }

    recentList.style.display = "block";

    recentList.innerHTML = searches.map(city => `
        <button class="recent-btn" data-city="${city}">
            ${city}
        </button>
    `).join("");

    recentList.querySelectorAll("button").forEach(button => {
        button.addEventListener("click", () => {
            cityInput.value = button.dataset.city;
            searchWeather();
        });
    });
}

// TODO 6: مؤشر التحميل
function showLoading() {
    loading.style.display = "block";
    weatherCard.style.display = "none";
    forecastSection.style.display = "none";
    errorMessage.style.display = "none";
}

function hideLoading() {
    loading.style.display = "none";
}

function showError(message) {
    errorMessage.textContent = message;
    errorMessage.style.display = "block";
}

// التهيئة
loadRecentSearches();
