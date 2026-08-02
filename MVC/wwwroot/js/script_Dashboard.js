document.addEventListener("DOMContentLoaded", function () {
    const chartElement = document.getElementById('usageChart');
    if (chartElement) {
        const ctx = chartElement.getContext('2d');
        new Chart(ctx, {
            type: 'line',
            data: {
                labels: ['Saturday', 'Sunday', 'Monday', 'Tuesday', 'Wednesday', 'Thursday', 'Friday'],
                datasets: [{
                    label: 'Number of Trips',
                    data: [120, 190, 300, 250, 280, 350, 400],
                    backgroundColor: 'rgba(56, 148, 102, 0.2)',
                    borderColor: '#389466',
                    borderWidth: 2,
                    pointBackgroundColor: '#2e7d32',
                    fill: true,
                    tension: 0.4
                }]
            },
            options: {
                responsive: true,
                maintainAspectRatio: false,
                plugins: { legend: { display: true, position: 'top' } },
                scales: {
                    y: { beginAtZero: true, grid: { color: '#e0e0e0' } },
                    x: { grid: { display: false } }
                }
            }
        });
    }

    setTimeout(() => {
        shakeBell();
    }, 3000);

    setInterval(() => {
        const badge = document.querySelector('.notif-badge');
        if (badge && parseInt(badge.innerText) > 0) {
            shakeBell();
        }
    }, 120000);

    const btn = document.getElementById('notifToggle');
    const dropdown = document.getElementById('notifDropdown');
    const notifBodyList = document.querySelector('.notif-body-list');

    function loadUnreadCount() {
        fetch('/Notifications/GetUnreadCount')
            .then(response => response.json())
            .then(count => {
                const badge = document.querySelector('.notif-badge');
                if (badge) {
                    badge.innerText = count;
                    badge.style.display = count > 0 ? 'flex' : 'none';
                }
            })
            .catch(err => console.error(err));
    }

    loadUnreadCount();

    if (btn && dropdown) {
        btn.addEventListener('click', function (e) {
            e.stopPropagation();
            dropdown.classList.toggle('show');

            if (dropdown.classList.contains('show')) {
                if (notifBodyList) {
                    notifBodyList.innerHTML = '<div class="loading-text">Loading notifications...</div>';
                }

                fetch('/Notifications/GetRecentNotifications')
                    .then(response => response.json())
                    .then(data => {
                        if (!notifBodyList) return;
                        notifBodyList.innerHTML = '';

                        if (data.length === 0) {
                            notifBodyList.innerHTML = '<div class="loading-text">No new notifications</div>';
                            return;
                        }

                        data.forEach(noti => {
                            const unreadClass = noti.isRead ? '' : 'unread';
                            const imageSrc = noti.senderImage ? noti.senderImage : '/images/default-avatar.png';
                            const itemHtml = `
                                <div class="notif-item-small ${unreadClass}" data-id="${noti.id}" data-target="${noti.targetId || ''}" style="display: flex; align-items: center; gap: 12px; padding: 10px 16px; border-bottom: 1px solid #f4f4f4; cursor: pointer;">
                                    <img src="${imageSrc}" style="width: 40px; height: 40px; border-radius: 50%; object-fit: cover; flex-shrink: 0;" />
                                    <div style="flex-grow: 1;">
                                        <div class="notif-title-small" style="font-size: 13px; font-weight: 600; margin-bottom: 2px;">${noti.title}</div>
                                        <div class="notif-content-small" style="font-size: 11px; color: #666; margin-bottom: 4px; line-height: 1.3;">${noti.content}</div>
                                        <div class="notif-time-small" style="font-size: 10px; color: #999;">${noti.timeAgo}</div>
                                    </div>
                                </div>
                            `;
                            notifBodyList.insertAdjacentHTML('beforeend', itemHtml);
                        });

                        bindNotificationClickEvents();
                    })
                    .catch(err => {
                        console.error(err));
                if (notifBodyList) {
                    notifBodyList.innerHTML = '<div class="loading-text" style="color: #dc3545;">Failed to load</div>';
                }
            });
    }
});

document.addEventListener('click', function (e) {
    if (!dropdown.contains(e.target) && !btn.contains(e.target)) {
        dropdown.classList.remove('show');
    }
});
    }

function bindNotificationClickEvents() {
    document.querySelectorAll('.notif-item-small').forEach(item => {
        item.addEventListener('click', function () {
            const notiId = this.getAttribute('data-id');
            const targetId = this.getAttribute('data-target');

            fetch(`/Notifications/MarkAsRead?id=${notiId}`, {
                method: 'POST'
            })
                .then(res => res.json())
                .then(result => {
                    if (result.success) {
                        if (targetId && targetId !== "null" && targetId !== "") {
                            window.location.href = `/Details/${targetId}`;
                        } else {
                            loadUnreadCount();
                            item.classList.remove('unread');
                        }
                    }
                })
                .catch(err => console.error(err));
        });
    });
}
});

function shakeBell() {
    const bell = document.querySelector('.notif-btn');
    if (bell) {
        bell.classList.add('shake');
        setTimeout(() => {
            bell.classList.remove('shake');
        }, 600);
    }
}