document.addEventListener('DOMContentLoaded', () => {
    const form = document.getElementById('email-form');
    const toInput = document.getElementById('to-input');
    const copyInput = document.getElementById('copy-input');
    const resultBox = document.getElementById('result-box');
    const resultCopy = document.getElementById('result-copy');
    const rulesList = document.getElementById('rules-list');
    const presetButtons = document.querySelectorAll('.preset');

    // Навешиваем клики на пресеты (Примеры 1-4)
    presetButtons.forEach(btn => {
        btn.addEventListener('click', () => {
            toInput.value = btn.dataset.to ?? '';
            copyInput.value = btn.dataset.copy ?? '';
            resultBox?.classList.add('hidden');
        });
    });

    // Обработка отправки формы
    form?.addEventListener('submit', async (e) => {
        e.preventDefault();

        const requestData = {
            to: toInput.value.trim(),
            copy: copyInput.value.trim()
        };

        try {
            const response = await fetch('/api/emails/process-copy', {
                method: 'POST',
                headers: { 'Content-Type': 'application/json' },
                body: JSON.stringify(requestData)
            });

            if (!response.ok) {
                throw new Error(`HTTP error! Status: ${response.status}`);
            }

            const data = await response.json();

            if (resultCopy) {
                resultCopy.textContent = data.copy ? data.copy : '(пусто)';
            }
            resultBox?.classList.remove('hidden');
        } catch (err) {
            if (resultCopy) {
                resultCopy.textContent = `Ошибка: ${err.message}`;
            }
            resultBox?.classList.remove('hidden');
            console.error('Ошибка при обработке email:', err);
        }
    });

    // Загрузка и отображение активных правил из бэкенда
    async function loadRules() {
        try {
            const response = await fetch('/api/emails/rules');
            if (!response.ok) return;

            const rules = await response.json();

            const itemsHtml = rules.map(r => {
                const additions = r.additions || [];
                const exceptions = r.exceptions || [];

                const additionsText = additions.length > 0 ? additions.join(', ') : 'нет';
                const exceptionsText = exceptions.length > 0 ? exceptions.join(', ') : 'нет';

                return `<li><b>${r.domain}</b> — Подстановка: ${additionsText} | Исключения: ${exceptionsText}</li>`;
            }).join('');

            if (rulesList) {
                rulesList.innerHTML = itemsHtml;
            }
        } catch (error) {
            console.error('Не удалось загрузить правила:', error);
        }
    }

    loadRules();
});