
const months = [
    "فروردین", "اردیبهشت", "خرداد",
    "تیر", "مرداد", "شهریور",
    "مهر", "آبان", "آذر",
    "دی", "بهمن", "اسفند"
];

const weekDays = ["ش", "ی", "د", "س", "چ", "پ", "ج"];

const toFa = (typeof window !== 'undefined' && window.toFa) ? window.toFa : (n => (n === null || n === undefined ? '' : String(n).replace(/\d/g, d => "۰۱۲۳۴۵۶۷۸۹"[d])));
const toEnDigits = (typeof window !== 'undefined' && window.toEnDigits) ? window.toEnDigits : (str => (str ? String(str).replace(/[۰-۹]/g, d => '۰۱۲۳۴۵۶۷۸۹'.indexOf(d)).replace(/[٠-٩]/g, d => '٠١٢٣٤٥٦٧٨٩'.indexOf(d)) : ''));

function gregorianToJdn(gy, gm, gd) {
    var a = Math.floor((14 - gm) / 12);
    var y = gy + 4800 - a;
    var m = gm + 12 * a - 3;
    return gd + Math.floor((153 * m + 2) / 5) + 365 * y + Math.floor(y / 4) - Math.floor(y / 100) + Math.floor(y / 400) - 32045;
}

function jdnToGregorian(jdn) {
    var a = jdn + 32044;
    var b = Math.floor((4 * a + 3) / 146097);
    var c = a - Math.floor(146097 * b / 4);
    var d = Math.floor((4 * c + 3) / 1461);
    var e = c - Math.floor(1461 * d / 4);
    var m = Math.floor((5 * e + 2) / 153);
    var day = e - Math.floor((153 * m + 2) / 5) + 1;
    var month = m + 3 - 12 * Math.floor(m / 10);
    var year = 100 * b + d - 4800 + Math.floor(m / 10);
    return { y: year, m: month, d: day };
}

function jalaliCal(jy) {
    var breaks = [-61, 9, 38, 199, 426, 686, 756, 818, 1111, 1181, 1210, 1635, 2060, 2097, 2192, 2262, 2324, 2394, 2456, 3178];
    var bl = breaks.length;
    var gy = jy + 621;
    var leapJ = -14;
    var jp = breaks[0];
    var jm, jump, leap, n, i;

    if (jy < jp || jy >= breaks[bl - 1]) {
        let mod = ((jy - 474) % 2820) + 474;
        let isLeap = (((mod + 38) * 682) % 2816) < 682;
        return { leap: isLeap ? 0 : 1, gy: gy, march: 21 };
    }

    for (i = 1; i < bl; i += 1) {
        jm = breaks[i];
        jump = jm - jp;
        if (jy < jm) break;
        leapJ = leapJ + Math.floor(jump / 33) * 8 + Math.floor((jump % 33) / 4);
        jp = jm;
    }
    n = jy - jp;
    leapJ = leapJ + Math.floor(n / 33) * 8 + Math.floor(((n % 33) + 3) / 4);
    if ((jump % 33) === 4 && jump - n === 4) leapJ += 1;

    var leapG = Math.floor(gy / 4) - Math.floor((Math.floor(gy / 100) + 1) * 3 / 4) - 150;
    var march = 20 + leapJ - leapG;
    if (jump - n < 6) n = n - jump + Math.floor((jump + 4) / 33) * 33;
    leap = (((n + 1) % 33) - 1) % 4;
    if (leap === -1) leap = 4;

    return { leap: leap, gy: gy, march: march };
}

function jalaliToJdn(jy, jm, jd) {
    var r = jalaliCal(jy);
    return gregorianToJdn(r.gy, 3, r.march) + (jm - 1) * 31 - Math.floor(jm / 7) * (jm - 7) + jd - 1;
}

function jdnToJalali(jdn) {
    var g = jdnToGregorian(jdn);
    var jy = g.y - 621;
    var r = jalaliCal(jy);
    var jdn1f = gregorianToJdn(r.gy, 3, r.march);
    var jd, jm, k;

    k = jdn - jdn1f;
    if (k >= 0) {
        if (k <= 185) {
            jm = 1 + Math.floor(k / 31);
            jd = (k % 31) + 1;
            return { y: jy, m: jm, d: jd };
        } else {
            k -= 186;
        }
    } else {
        jy -= 1;
        r = jalaliCal(jy);
        jdn1f = gregorianToJdn(r.gy, 3, r.march);
        k = jdn - jdn1f;
        if (k >= 186) {
            k -= 186;
        } else {
            jm = 1 + Math.floor(k / 31);
            jd = (k % 31) + 1;
            return { y: jy, m: jm, d: jd };
        }
    }
    jm = 7 + Math.floor(k / 30);
    jd = (k % 30) + 1;
    return { y: jy, m: jm, d: jd };
}

function isLeapJalali(jy) {
    return jalaliCal(jy).leap === 0;
}

function jalaliMonthDays(y, m) {
    if (m <= 6) return 31;
    if (m <= 11) return 30;
    return isLeapJalali(y) ? 30 : 29;
}

function toJalali(gy, gm, gd) {
    var jdn = gregorianToJdn(gy, gm, gd);
    return jdnToJalali(jdn);
}

function toGregorian(jy, jm, jd) {
    var jdn = jalaliToJdn(jy, jm, jd);
    return jdnToGregorian(jdn);
}

function getFirstDayOfMonth(y, m) {
    let g = toGregorian(y, m, 1);
    let date = new Date(g.y, g.m - 1, g.d);
    let d = date.getDay();
    return (d + 1) % 7;
}

window.isLeapJalali = isLeapJalali;
window.jalaliMonthDays = jalaliMonthDays;
window.toJalali = toJalali;
window.toGregorian = toGregorian;
window.toFa = toFa;

class JalaliDatePicker {
    constructor(input) {
        this.input = input;
        this.input.dataset.jdpInit = 'true';

        let now = new Date();
        this.today = toJalali(now.getFullYear(), now.getMonth() + 1, now.getDate());

        let initDate = null;
        if (this.input.value && this.input.value.trim()) {
            let val = toEnDigits(this.input.value.trim()).replace(/-/g, '/');
            let parts = val.split('/');
            if (parts.length === 3) {
                let py = parseInt(parts[0], 10);
                let pm = parseInt(parts[1], 10);
                let pd = parseInt(parts[2], 10);
                if (!isNaN(py) && !isNaN(pm) && !isNaN(pd) && py > 1300 && pm >= 1 && pm <= 12 && pd >= 1 && pd <= 31) {
                    initDate = { y: py, m: pm, d: pd };
                }
            }
        }

        if (!initDate && this.input.dataset.gregorian) {
            let gParts = this.input.dataset.gregorian.split('-');
            if (gParts.length === 3) {
                let gy = parseInt(gParts[0], 10);
                let gm = parseInt(gParts[1], 10);
                let gd = parseInt(gParts[2], 10);
                if (!isNaN(gy) && !isNaN(gm) && !isNaN(gd)) {
                    initDate = toJalali(gy, gm, gd);
                }
            }
        }

        if (initDate) {
            this.selected = { y: initDate.y, m: initDate.m, d: initDate.d };
            this.current = { y: initDate.y, m: initDate.m };
        } else {
            this.selected = null;
            this.current = { y: this.today.y, m: this.today.m };
        }

        this.view = "days";
        this.build();
        this.render();
    }

    build() {
        this.container = document.createElement("div");
        this.container.className = "jalali-calendar";
        this.container.innerHTML = `
        <div class="jc-header">
            <button type="button" class="jc-prev">‹</button>
            <div class="jc-title">
                <span class="jc-month-label"></span>
                <span class="jc-year-label"></span>
            </div>
            <button type="button" class="jc-next">›</button>
        </div>
        <div class="jc-week"></div>
        <div class="jc-body"></div>
        <div class="jc-footer">
            <button type="button" class="today">امروز</button>
        </div>
        `;
        document.body.appendChild(this.container);

        this.input.addEventListener("focus", () => this.open());
        this.input.addEventListener("click", () => this.open());

        this.container.addEventListener("click", (e) => {
            e.stopPropagation();
        });

        this.container.querySelector(".jc-prev").onclick = () => this.prev();
        this.container.querySelector(".jc-next").onclick = () => this.next();
        this.container.querySelector(".today").onclick = () => this.goToday();

        this.container.querySelector(".jc-month-label").onclick = () => {
            this.view = "months";
            this.render();
        };

        this.container.querySelector(".jc-year-label").onclick = () => {
            this.view = "years";
            this.render();
        };

        document.addEventListener("click", (e) => {
            if (!this.container.contains(e.target) && e.target !== this.input) {
                this.container.style.display = "none";
            }
        });

        window.addEventListener("aorc-holidays-changed", () => {
            if (this.container && this.container.style.display !== "none" && this.view === "days") {
                this.renderDays();
            }
        });
    }

    open() {
        if (this.input.value && this.input.value.trim()) {
            let val = toEnDigits(this.input.value.trim()).replace(/-/g, '/');
            let parts = val.split('/');
            if (parts.length === 3) {
                let py = parseInt(parts[0], 10);
                let pm = parseInt(parts[1], 10);
                let pd = parseInt(parts[2], 10);
                if (!isNaN(py) && !isNaN(pm) && !isNaN(pd) && py > 1300 && pm >= 1 && pm <= 12 && pd >= 1 && pd <= 31) {
                    this.selected = { y: py, m: pm, d: pd };
                    this.current = { y: py, m: pm };
                }
            }
        }

        let rect = this.input.getBoundingClientRect();
        let calHeight = 290;
        let calWidth = 300;

        let top = rect.bottom + window.scrollY + 4;
        let left = rect.left + window.scrollX;

        if (rect.bottom + calHeight > window.innerHeight) {
            top = rect.top + window.scrollY - calHeight - 4;
        }

        if (left + calWidth > window.innerWidth) {
            left = window.innerWidth - calWidth - 10;
        }

        this.container.style.top = Math.max(10, top) + "px";
        this.container.style.left = Math.max(10, left) + "px";
        this.container.style.display = "block";
        this.render();
    }

    render() {
        this.renderHeader();
        if (this.view === "days") {
            this.container.querySelector(".jc-week").style.display = "grid";
            this.container.querySelector(".jc-footer").style.display = "flex";
            this.renderWeek();
            this.renderDays();
        }
        if (this.view === "months") {
            this.container.querySelector(".jc-week").style.display = "none";
            this.container.querySelector(".jc-footer").style.display = "none";
            this.renderMonths();
        }
        if (this.view === "years") {
            this.container.querySelector(".jc-week").style.display = "none";
            this.container.querySelector(".jc-footer").style.display = "none";
            this.renderYears();
        }
    }

    renderHeader() {
        this.container.querySelector(".jc-month-label").textContent = months[this.current.m - 1];
        this.container.querySelector(".jc-year-label").textContent = toFa(this.current.y);
    }

    renderWeek() {
        let w = this.container.querySelector(".jc-week");
        w.innerHTML = "";
        weekDays.forEach(d => {
            let el = document.createElement("div");
            el.textContent = d;
            w.appendChild(el);
        });
    }

    renderDays() {
        let body = this.container.querySelector(".jc-body");
        body.innerHTML = "";
        body.className = "jc-body jc-days";

        let firstDay = getFirstDayOfMonth(this.current.y, this.current.m);
        for (let i = 0; i < firstDay; i++) {
            let blank = document.createElement("div");
            blank.className = "jc-blank";
            body.appendChild(blank);
        }

        let days = jalaliMonthDays(this.current.y, this.current.m);
        const pad = n => (n < 10 ? '0' + n : '' + n);
        for (let i = 1; i <= days; i++) {
            let d = document.createElement("div");
            d.textContent = toFa(i);

            let weekIndex = (firstDay + i - 1) % 7;
            if (weekIndex === 6) {
                d.classList.add("friday");
                d.title = "جمعه";
            }

            const dateKey = `${this.current.y}-${pad(this.current.m)}-${pad(i)}`;
            const holiday = (typeof window.getJalaliHoliday === 'function')
                ? window.getJalaliHoliday(dateKey)
                : (window.JALALI_HOLIDAY_MAP ? window.JALALI_HOLIDAY_MAP[dateKey] : null);

            if (holiday) {
                if (holiday.isUnofficial) {
                    d.classList.add("unofficial-holiday");
                    const hTitle = holiday.title || 'تعطیلی اضطراری / غیررسمی';
                    d.title = d.title ? `${d.title} (تعطیلی اضطراری: ${hTitle})` : `تعطیلی اضطراری: ${hTitle}`;
                } else {
                    d.classList.add("holiday");
                    const hTitle = holiday.title || (holiday.titles && holiday.titles.join('، ')) || 'تعطیل رسمی';
                    d.title = d.title ? `${d.title} (${hTitle})` : hTitle;
                }
            }

            if (this.today.y === this.current.y && this.today.m === this.current.m && this.today.d === i) {
                d.classList.add("today");
            }

            if (this.selected && this.selected.y === this.current.y && this.selected.m === this.current.m && this.selected.d === i) {
                d.classList.add("selected");
            }

            d.onclick = () => this.selectDay(i);
            body.appendChild(d);
        }
    }

    renderMonths() {
        let body = this.container.querySelector(".jc-body");
        body.innerHTML = "";
        body.className = "jc-body jc-month-grid";
        months.forEach((m, i) => {
            let el = document.createElement("div");
            el.textContent = m;
            if (i + 1 === this.current.m) el.classList.add("active");
            el.onclick = () => {
                this.current.m = i + 1;
                this.view = "days";
                this.render();
            };
            body.appendChild(el);
        });
    }

    renderYears() {
        let body = this.container.querySelector(".jc-body");
        body.innerHTML = "";
        body.className = "jc-body jc-year-grid";

        let currentY = this.current ? this.current.y : (this.today ? this.today.y : 1404);
        let startYear = 1300;
        let endYear = 1450;

        let activeEl = null;

        for (let y = startYear; y <= endYear; y++) {
            let el = document.createElement("div");
            el.textContent = toFa(y);
            if (y === currentY) {
                el.classList.add("active");
                activeEl = el;
            }
            el.onclick = () => {
                this.current.y = y;
                this.view = "months";
                this.render();
            };
            body.appendChild(el);
        }

        if (activeEl) {
            setTimeout(() => {
                activeEl.scrollIntoView({ block: "center", behavior: "instant" });
            }, 10);
        }
    }

    selectDay(d) {
        this.selected = { y: this.current.y, m: this.current.m, d: d };

        let g = toGregorian(this.current.y, this.current.m, d);
        this.input.dataset.gregorian = `${g.y}-${String(g.m).padStart(2, '0')}-${String(g.d).padStart(2, '0')}`;

        const formattedVal = toFa(this.current.y) + "/" + toFa(String(this.current.m).padStart(2, "0")) + "/" + toFa(String(d).padStart(2, "0"));
        this.input.value = formattedVal;

        this.input.dispatchEvent(new Event('input', { bubbles: true }));
        this.input.dispatchEvent(new Event('change', { bubbles: true }));

        this.container.style.display = "none";
    }

    prev() {
        if (this.view === "years") {
            this.current.y -= 10;
            this.render();
            return;
        }
        this.current.m--;
        if (this.current.m < 1) {
            this.current.m = 12;
            this.current.y--;
        }
        this.render();
    }

    next() {
        if (this.view === "years") {
            this.current.y += 10;
            this.render();
            return;
        }
        this.current.m++;
        if (this.current.m > 12) {
            this.current.m = 1;
            this.current.y++;
        }
        this.render();
    }

    goToday() {
        this.current = { y: this.today.y, m: this.today.m };
        this.selectDay(this.today.d);
    }
}

window.JalaliDatePicker = JalaliDatePicker;

window.initAorcDatePickers = function (rootElement = document) {
    const isDateField = (input) => {
        if (!input || input.dataset.jdpInit || input.dataset.jdpDisabled) return false;
        if (input.classList.contains('jalali-date') || input.classList.contains('persian-date') || input.hasAttribute('data-datepicker') || input.hasAttribute('data-jdp')) return true;

        const name = (input.name || '').toLowerCase();
        const id = (input.id || '').toLowerCase();
        const placeholder = (input.placeholder || '').toLowerCase();
        const label = (input.labels && input.labels[0] ? input.labels[0].innerText : '').toLowerCase();
        const type = (input.type || '').toLowerCase();

        if (type === 'date' || type === 'date-jalali') return true;

        if (name.includes('certificate') || id.includes('certificate') ||
            name.includes('number') || id.includes('number') ||
            name.includes('code') || id.includes('code') ||
            name.includes('national') || id.includes('national') ||
            label.includes('شناسنامه') || label.includes('کد ملی') || label.includes('شماره')) {
            return false;
        }

        if (name.includes('birthdate') || id.includes('birthdate') || name.includes('datebirth') || id.includes('datebirth')) return true;
        if (name.endsWith('date') || id.endsWith('date') || name.startsWith('date') || id.startsWith('date')) return true;
        if (name.includes('date') || id.includes('date')) return true;

        return false;
    };

    const inputs = rootElement.querySelectorAll ? rootElement.querySelectorAll('input') : [];
    inputs.forEach(input => {
        if (isDateField(input)) {
            input.classList.add('jalali-date');
            new JalaliDatePicker(input);
        }
    });
};

document.addEventListener("DOMContentLoaded", () => {
    window.initAorcDatePickers();

    const observer = new MutationObserver((mutations) => {
        mutations.forEach(mutation => {
            mutation.addedNodes.forEach(node => {
                if (node.nodeType === 1) {
                    if (node.tagName === 'INPUT') {
                        window.initAorcDatePickers(node.parentNode || document);
                    } else {
                        window.initAorcDatePickers(node);
                    }
                }
            });
        });
    });

    observer.observe(document.body, { childList: true, subtree: true });
});