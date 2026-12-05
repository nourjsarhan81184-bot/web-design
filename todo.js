
/**
 * تطبيق قائمة المهام - الأسبوع 09
 */

// TODO 1: اختيار عناصر DOM

const taskInput = document.getElementById("taskInput");
const addBtn = document.getElementById("addBtn");
const taskList = document.getElementById("taskList");
const filterButtons = document.querySelectorAll("[data-filter]");
const clearCompletedBtn = document.getElementById("clearCompletedBtn");
const activeCount = document.getElementById("activeCount");
const emptyState = document.getElementById("emptyState");

let currentFilter = "all";

// TODO 2: إضافة مهمة

function addTask() {
    const taskText = taskInput.value.trim();

    if (taskText === "") {
        return;
    }

    const li = document.createElement("li");
    li.className = "task-item";

    li.innerHTML = `
        <input type="checkbox" class="task-checkbox">
        <span class="task-text"></span>
        <button class="delete-btn">حذف</button>
    `;

    li.querySelector(".task-text").textContent = taskText;

    taskList.appendChild(li);

    taskInput.value = "";
    taskInput.focus();

    updateCounter();
    updateEmptyState();
    applyFilter();
}

addBtn.addEventListener("click", addTask);

taskInput.addEventListener("keydown", function(e) {
    if (e.key === "Enter") {
        addTask();
    }
});

// TODO 3: تبديل حالة الإكمال

taskList.addEventListener("click", function(e) {
    if (e.target.classList.contains("task-checkbox")) {
        const li = e.target.closest(".task-item");

        li.classList.toggle("completed");

        updateCounter();
    }
});

// TODO 4: حذف المهمة مع الحركة

taskList.addEventListener("click", function(e) {
    if (e.target.classList.contains("delete-btn")) {
        const li = e.target.closest(".task-item");

        li.classList.add("removing");

        setTimeout(function() {
            li.remove();
            updateCounter();
            updateEmptyState();
        }, 300);
    }
});

// TODO 5: تصفية المهام

filterButtons.forEach(function(btn) {
    btn.addEventListener("click", function() {
        filterButtons.forEach(function(button) {
            button.classList.remove("active");
        });

        btn.classList.add("active");

        currentFilter = btn.dataset.filter;

        applyFilter();
    });
});

function applyFilter() {
    const tasks = taskList.querySelectorAll(".task-item");

    tasks.forEach(function(task) {
        const isCompleted = task.classList.contains("completed");

        if (currentFilter === "all") {
            task.style.display = "flex";
        } else if (currentFilter === "active") {
            task.style.display = isCompleted ? "none" : "flex";
        } else if (currentFilter === "completed") {
            task.style.display = isCompleted ? "flex" : "none";
        }
    });
}

// TODO 6: تعديل المهمة بالنقر المزدوج

taskList.addEventListener("dblclick", function(e) {
    if (e.target.classList.contains("task-text")) {
        const span = e.target;
        const oldText = span.textContent;
        const li = span.closest(".task-item");

        const input = document.createElement("input");
        input.className = "task-text-input";
        input.value = oldText;

        span.replaceWith(input);

        input.focus();
        input.select();

        let saved = false;

        function saveEdit() {
            if (saved) return;
            saved = true;

            const newText = input.value.trim();

            if (newText !== "") {
                const newSpan = document.createElement("span");
                newSpan.className = "task-text";
                newSpan.textContent = newText;

                input.replaceWith(newSpan);
            } else {
                li.remove();
                updateCounter();
                updateEmptyState();
            }
        }

        input.addEventListener("blur", saveEdit);

        input.addEventListener("keydown", function(event) {
            if (event.key === "Enter") {
                saveEdit();
            }
        });
    }
});

// TODO 7: تحديث عدّاد المهام

function updateCounter() {
    const count = taskList.querySelectorAll(
        ".task-item:not(.completed)"
    ).length;

    activeCount.textContent = count;
}

// TODO 8: حذف جميع المهام المكتملة

clearCompletedBtn.addEventListener("click", function() {
    const completedTasks = taskList.querySelectorAll(
        ".task-item.completed"
    );

    completedTasks.forEach(function(task) {
        task.classList.add("removing");

        setTimeout(function() {
            task.remove();
            updateCounter();
            updateEmptyState();
        }, 300);
    });
});

// تحديث حالة القائمة الفارغة

function updateEmptyState() {
    const tasks = taskList.querySelectorAll(".task-item");

    if (tasks.length === 0) {
        emptyState.style.display = "block";
    } else {
        emptyState.style.display = "none";
    }
}

// التهيئة عند بدء التشغيل

updateCounter();
updateEmptyState();
س