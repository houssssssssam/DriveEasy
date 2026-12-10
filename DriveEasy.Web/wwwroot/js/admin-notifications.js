// Notifications en temps réel pour l'admin (chargé uniquement pour le rôle Admin)
(function () {
    if (!window.signalR) return; // bibliothèque indisponible (pas d'internet)

    const container = document.getElementById('adminToasts');

    function el(tag, className, text) {
        const node = document.createElement(tag);
        node.className = className;
        // textContent et jamais innerHTML : le nom vient du client
        if (text) node.textContent = text;
        return node;
    }

    function updatePendingCount(count) {
        document.querySelectorAll('[data-pending-count]').forEach(node => {
            node.textContent = count;
            if (node.classList.contains('badge')) node.classList.toggle('d-none', count === 0);
        });
    }

    function showToast(n) {
        const toast = el('div', 'toast');
        toast.setAttribute('role', 'alert');

        const header = el('div', 'toast-header');
        header.append(el('i', 'bi bi-bell-fill text-warning me-2'),
            el('strong', 'me-auto', 'Nouvelle réservation'),
            el('small', 'text-muted', n.number));
        const close = el('button', 'btn-close');
        close.type = 'button';
        close.dataset.bsDismiss = 'toast';
        close.setAttribute('aria-label', 'Fermer');
        header.append(close);

        const body = el('div', 'toast-body');
        const link = el('a', 'btn btn-sm btn-warning mt-2', 'Voir les demandes');
        link.href = container.dataset.url;
        body.append(el('div', 'fw-bold', n.clientName),
            el('div', '', n.carName + ' - ' + n.total),
            el('div', 'text-muted small', n.period), link);

        toast.append(header, body);
        container.append(toast);
        toast.addEventListener('hidden.bs.toast', () => toast.remove());
        new bootstrap.Toast(toast, { delay: 10000 }).show();
    }

    const connection = new signalR.HubConnectionBuilder()
        .withUrl(container.dataset.hub)
        .withAutomaticReconnect()
        .build();

    connection.on('ReservationCreated', n => {
        updatePendingCount(n.pendingCount);
        showToast(n);
    });

    // Nouvel essai toutes les 5 s si le serveur ne répond pas
    function start() {
        connection.start().catch(() => setTimeout(start, 5000));
    }
    connection.onclose(() => setTimeout(start, 5000));
    start();
})();
