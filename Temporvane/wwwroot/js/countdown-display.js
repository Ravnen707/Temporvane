const secondsPerUnit = {
    weeks: 604800,
    days: 86400,
    hours: 3600,
    minutes: 60,
    seconds: 1
};

function addCalendarMonths(date, months) {
    const result = new Date(date);
    const day = result.getUTCDate();
    result.setUTCDate(1);
    result.setUTCMonth(result.getUTCMonth() + months);

    const lastDay = new Date(result);
    lastDay.setUTCMonth(lastDay.getUTCMonth() + 1, 0);
    result.setUTCDate(Math.min(day, lastDay.getUTCDate()));

    return result;
}

function calculateRemaining(now, target, units) {
    const values = {};
    let cursor = new Date(Math.min(now, target));
    const end = new Date(target);

    for (const [unit, monthsPerUnit] of [["years", 12], ["months", 1]]) {
        if (!units.includes(unit)) {
            continue;
        }

        const monthDifference = (end.getUTCFullYear() - cursor.getUTCFullYear()) * 12
            + end.getUTCMonth() - cursor.getUTCMonth();
        let count = Math.floor(monthDifference / monthsPerUnit);
        let next = addCalendarMonths(cursor, count * monthsPerUnit);
        if (next > end) {
            count--;
            next = addCalendarMonths(cursor, count * monthsPerUnit);
        }

        values[unit] = count;
        cursor = next;
    }

    let remainingSeconds = Math.floor((end - cursor) / 1000);
    for (const [unit, seconds] of Object.entries(secondsPerUnit)) {
        if (units.includes(unit)) {
            values[unit] = Math.floor(remainingSeconds / seconds);
            remainingSeconds %= seconds;
        }
    }

    return values;
}

const countdowns = Array.from(document.querySelectorAll("[data-target]"), countdown => {
    const digits = Array.from(countdown.querySelectorAll("[data-unit]"));
    return {
        target: Date.parse(countdown.dataset.target),
        digits,
        units: digits.map(digit => digit.dataset.unit)
    };
}).filter(countdown => Number.isFinite(countdown.target));

function updateCountdowns() {
    const now = Date.now();
    for (const { target, digits, units } of countdowns) {
        const values = calculateRemaining(now, target, units);
        for (const digit of digits) {
            const value = String(values[digit.dataset.unit]).padStart(2, "0");
            if (digit.textContent !== value) {
                digit.textContent = value;
            }
        }
    }
}

if (countdowns.length > 0) {
    updateCountdowns();
    window.setInterval(updateCountdowns, 1000);
}
