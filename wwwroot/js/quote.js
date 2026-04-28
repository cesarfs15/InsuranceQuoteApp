/* ================================================================
   quote.js  –  Lógica de formulario multi-paso
   Campos condicionales, validación de porcentajes, UX
   ================================================================ */

document.addEventListener('DOMContentLoaded', () => {

  // ── Valores por defecto 0 en campos numéricos vacíos ──────────
  document.querySelectorAll('input[type="number"]').forEach(el => {
    if (el.value === '') el.value = '0';
  });

  // ── Campos condicionales (mostrar/ocultar) ─────────────────────
  document.querySelectorAll('[data-toggle-target]').forEach(trigger => {
    const targetId  = trigger.dataset.toggleTarget;
    const showWhen  = trigger.dataset.showWhen ?? 'true';
    const target    = document.getElementById(targetId);
    if (!target) return;

    const update = () => {
      const val = getGroupValue(trigger);
      const show = val === showWhen;
      target.classList.toggle('visible', show);

      // Limpiar requeridos ocultos para no bloquear submit
      target.querySelectorAll('[required]').forEach(el => {
        el.dataset.wasRequired = el.required;
        el.required = show;
      });
    };

    // Escuchar el grupo completo de radios
    const name = trigger.name;
    document.querySelectorAll(`[name="${name}"]`).forEach(r => r.addEventListener('change', update));
    update();
  });

  function getGroupValue(el) {
    if (el.type === 'radio') {
      const checked = document.querySelector(`[name="${el.name}"]:checked`);
      return checked ? checked.value : '';
    }
    if (el.type === 'checkbox') return el.checked ? 'true' : 'false';
    return el.value;
  }

  // ── Validador de porcentajes (suma = 100) ──────────────────────
  document.querySelectorAll('[data-pct-group]').forEach(container => {
    const inputs    = container.querySelectorAll('input[type="number"]');
    const indicator = container.querySelector('[data-pct-total]');
    if (!indicator) return;

    const recalc = () => {
      let sum = 0;
      inputs.forEach(i => { sum += parseFloat(i.value) || 0; });
      indicator.textContent = sum.toFixed(1) + '%';
      const ok = Math.abs(sum - 100) < 0.05;
      indicator.parentElement.classList.toggle('ok',   ok);
      indicator.parentElement.classList.toggle('over', !ok && sum > 0);
    };

    inputs.forEach(i => i.addEventListener('input', recalc));
    recalc();
  });

  // ── Tabla de tipos de trabajo: total directo y subcontratado ──
  const workTable = document.querySelector('#work-types-table');
  if (workTable) {
    const totalDirect = document.querySelector('#total-direct');
    const totalSubbed = document.querySelector('#total-subbed');

    const recalcTable = () => {
      let sumD = 0, sumS = 0;
      workTable.querySelectorAll('tbody tr').forEach(row => {
        sumD += parseFloat(row.querySelector('.pct-direct')?.value) || 0;
        sumS += parseFloat(row.querySelector('.pct-subbed')?.value) || 0;
      });
      if (totalDirect) {
        totalDirect.textContent = sumD.toFixed(1) + '%';
        totalDirect.parentElement.classList.toggle('ok',   Math.abs(sumD - 100) < 0.05 && sumD > 0);
        totalDirect.parentElement.classList.toggle('over', sumD > 100);
      }
      if (totalSubbed) {
        totalSubbed.textContent = sumS.toFixed(1) + '%';
        totalSubbed.parentElement.classList.toggle('ok',   Math.abs(sumS - 100) < 0.05 && sumS > 0);
        totalSubbed.parentElement.classList.toggle('over', sumS > 100);
      }
    };

    workTable.querySelectorAll('input[type="number"]')
      .forEach(i => i.addEventListener('input', recalcTable));
    recalcTable();
  }

  // ── Formato de moneda en inputs ───────────────────────────────
  document.querySelectorAll('[data-currency]').forEach(input => {
    input.addEventListener('blur', () => {
      const num = parseFloat(input.value.replace(/,/g, ''));
      if (!isNaN(num)) input.value = num.toLocaleString('en-US', { minimumFractionDigits: 2 });
    });
    input.addEventListener('focus', () => {
      input.value = input.value.replace(/,/g, '');
    });
  });

  // ── Auto-focus al primer campo con error ─────────────────────
  const firstError = document.querySelector('.is-invalid, .field-validation-error');
  if (firstError) {
    firstError.scrollIntoView({ behavior: 'smooth', block: 'center' });
    firstError.focus();
  }

  // ── Confirmar envío final ─────────────────────────────────────
  const submitForm = document.getElementById('final-submit-form');
  if (submitForm) {
    submitForm.addEventListener('submit', e => {
      const confirmed = window.confirm(
        '¿Está seguro de que desea enviar su cotización? Una vez enviada no podrá editarse.'
      );
      if (!confirmed) e.preventDefault();
    });
  }

  // ── Progreso de pasos: marcar completados via data attr ──────
  document.querySelectorAll('.step-item[data-completed="true"]').forEach(item => {
    item.classList.add('completed');
  });

});
