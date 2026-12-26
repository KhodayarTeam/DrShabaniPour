
const AorcToast = (function () {
  let container = null;
  const recentMessages = new Map();
  const MAX_TOASTS = 2;
  function getContainer() {
    if (!container || !document.body.contains(container)) {
      container = document.createElement('div');
      container.className = 'aorc-toast-container';
      document.body.appendChild(container);
    }
    return container;
  }
  function sanitizeErrorText(msg) {
    if (!msg || typeof msg !== 'string') return 'خطایی در انجام عملیات رخ داده است.';
    let clean = msg.trim().replace(/^Error:\s*/i, '').trim();
    if (!clean) return 'خطایی در انجام عملیات رخ داده است.';

    if (/[\u0600-\u06FF]/.test(clean)) {
      return clean;
    }

    const lower = clean.toLowerCase();
    if (lower.includes('failed to fetch') || lower.includes('networkerror') || lower.includes('network request failed')) {
      return 'خطا در برقراری ارتباط با سرور. لطفاً اتصال شبکه را بررسی نمایید.';
    }
    if (lower.includes('unauthorized') || lower.includes('401')) {
      return 'نشست کاربری شما منقضی شده است. لطفاً مجدداً وارد سیستم شوید.';
    }
    if (lower.includes('forbidden') || lower.includes('403')) {
      return 'شما دسترسی لازم برای این عملیات را ندارید.';
    }
    if (lower.includes('timeout') || lower.includes('timed out') || lower.includes('aborterror')) {
      return 'مهلت پاسخگویی سرور به پایان رسید. لطفاً مجدداً تلاش نمایید.';
    }
    if (lower.includes('500') || lower.includes('internal server') || lower.includes('exception') || lower.includes('sql') || lower.includes('dbcontext') || lower.includes('nullreference')) {
      return 'خطای سیستمی در پردازش اطلاعات رخ داده است. لطفاً مجدداً تلاش نمایید.';
    }
    if (lower.includes('bad request') || lower.includes('400')) {
      return 'اطلاعات ارسالی معتبر نمی‌باشد. لطفاً مقادیر ورودی را بررسی نمایید.';
    }
    if (lower.includes('not found') || lower.includes('404')) {
      return 'اطلاعات مورد نظر در سرور یافت نشد.';
    }

    return 'خطایی در انجام عملیات رخ داده است. لطفاً مجدداً تلاش نمایید.';
  }
  function show(message, type = 'success', duration = 4000) {
    if (!message || typeof message !== 'string') return;
    let cleanMsg = message.trim();
    if (!cleanMsg) return;

    if (type === 'danger' || type === 'error') {
      cleanMsg = sanitizeErrorText(cleanMsg);
    }

    const now = Date.now();
    const lastSeen = recentMessages.get(cleanMsg);
    if (lastSeen && (now - lastSeen < 2500)) {
      return;
    }
    recentMessages.set(cleanMsg, now);

    if (recentMessages.size > 20) {
      for (const [k, time] of recentMessages.entries()) {
        if (now - time > 5000) recentMessages.delete(k);
      }
    }

    const parent = getContainer();

    const activeToasts = parent.querySelectorAll('.aorc-toast');
    if (activeToasts.length >= MAX_TOASTS) {
      for (let i = 0; i <= activeToasts.length - MAX_TOASTS; i++) {
        if (activeToasts[i]) activeToasts[i].remove();
      }
    }

    const toast = document.createElement('div');
    toast.className = `aorc-toast toast-${type}`;

    let iconClass = 'bi-check-circle-fill text-success';
    if (type === 'warning') iconClass = 'bi-exclamation-triangle-fill text-warning';
    if (type === 'danger' || type === 'error') iconClass = 'bi-x-circle-fill text-danger';
    if (type === 'info') iconClass = 'bi-info-circle-fill text-info';

    toast.innerHTML = `
      <button type="button" class="btn-close ms-2 me-0 aorc-toast-close-btn" aria-label="بستن" onclick="this.closest('.aorc-toast').remove()"></button>
      <div class="aorc-toast-content">
        <i class="bi ${iconClass}"></i>
        <span>${cleanMsg}</span>
      </div>
    `;

    parent.appendChild(toast);

    setTimeout(() => {
      if (toast.parentElement) {
        toast.style.transition = 'opacity 0.25s ease, transform 0.25s ease';
        toast.style.opacity = '0';
        toast.style.transform = 'translateY(-8px)';
        setTimeout(() => {
          if (toast.parentElement) toast.remove();
        }, 250);
      }
    }, duration);
  }
  function workflow(message, nextSteps = [], duration = 8000) {
    if (!message || typeof message !== 'string') return;
    const cleanMsg = message.trim();
    if (!cleanMsg) return;

    const now = Date.now();
    const lastSeen = recentMessages.get(cleanMsg);
    if (lastSeen && (now - lastSeen < 2500)) {
      return;
    }
    recentMessages.set(cleanMsg, now);

    if (recentMessages.size > 20) {
      for (const [k, time] of recentMessages.entries()) {
        if (now - time > 5000) recentMessages.delete(k);
      }
    }

    const parent = getContainer();

    const activeToasts = parent.querySelectorAll('.aorc-toast');
    if (activeToasts.length >= MAX_TOASTS) {
      for (let i = 0; i <= activeToasts.length - MAX_TOASTS; i++) {
        if (activeToasts[i]) activeToasts[i].remove();
      }
    }

    const toast = document.createElement('div');
    toast.className = 'aorc-toast toast-success aorc-toast-workflow';

    const stepsArray = Array.isArray(nextSteps) ? nextSteps : [];
    const buttonsHtml = stepsArray.map(step => {
      const safeLabel = (step.label || '').replace(/"/g, '&quot;');
      const safeUrl = (step.url || '#').replace(/'/g, "\\'");
      return `<button type="button" class="aorc-toast-btn" onclick="window.location.href='${safeUrl}'">${safeLabel}</button>`;
    }).join('');

    toast.innerHTML = `
      <div class="aorc-toast-header">
        <div class="d-flex align-items-center gap-2">
          <i class="bi bi-check-circle-fill text-success" style="font-size: 0.95rem;"></i>
          <span class="fw-semibold aorc-toast-workflow-title">${cleanMsg}</span>
        </div>
        <button type="button" class="btn-close aorc-toast-close-btn" aria-label="بستن" onclick="this.closest('.aorc-toast').remove()"></button>
      </div>
      ${stepsArray.length > 0 ? `
        <div class="aorc-toast-actions">
          <button type="button" class="aorc-toast-dismiss" onclick="this.closest('.aorc-toast').remove()">بعداً</button>
          <div class="d-flex align-items-center gap-1.5 flex-wrap ms-auto">
            ${buttonsHtml}
          </div>
        </div>
      ` : ''}
    `;

    parent.appendChild(toast);

    setTimeout(() => {
      if (toast.parentElement) {
        toast.style.transition = 'opacity 0.25s ease, transform 0.25s ease';
        toast.style.opacity = '0';
        toast.style.transform = 'translateY(-8px)';
        setTimeout(() => {
          if (toast.parentElement) toast.remove();
        }, 250);
      }
    }, duration);
  }
  return {
    show: show,
    success: (msg, dur) => show(msg, 'success', dur),
    warning: (msg, dur) => show(msg, 'warning', dur),
    danger: (msg, dur) => show(msg, 'danger', dur),
    error: (msg, dur) => show(msg, 'danger', dur),
    info: (msg, dur) => show(msg, 'info', dur),
    workflow: (msg, steps, dur) => workflow(msg, steps, dur)
  };
})();
