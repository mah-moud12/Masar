document.addEventListener('DOMContentLoaded', () => {

    const searchInput = document.getElementById('searchInput');
    const tableBody = document.getElementById('userTable');
    const rows = tableBody.querySelectorAll('tr');

    searchInput.addEventListener('input', function () {
        const searchTerm = this.value.toLowerCase().trim();

        rows.forEach(row => {
            const name = row.cells[0].textContent.toLowerCase();
            const email = row.cells[1].textContent.toLowerCase();

            if (name.includes(searchTerm) || email.includes(searchTerm)) {
                row.style.display = '';
            } else {
                row.style.display = 'none';
            }
        });
    });

    const sortSelect = document.getElementById('sortSelect');
    sortSelect.addEventListener('change', function () {
        const sortBy = this.value;
        const rowsArray = Array.from(rows);

        rowsArray.sort((a, b) => {
            if (sortBy === 'newest') {
                const dateA = new Date(a.cells[4].textContent);
                const dateB = new Date(b.cells[4].textContent);
                return dateB - dateA;
            } else if (sortBy === 'rating') {
                const tripsA = parseInt(a.cells[5].textContent);
                const tripsB = parseInt(b.cells[5].textContent);
                return tripsB - tripsA;
            }
            return 0;
        });

        tableBody.innerHTML = '';
        rowsArray.forEach(row => tableBody.appendChild(row));
    });

    const paginationBtns = document.querySelectorAll('.p-btn:not(:disabled)');
    paginationBtns.forEach(btn => {
        btn.addEventListener('click', function () {
            if (this.textContent.trim() === 'Previous' || this.textContent.trim() === 'Next') return;

            document.querySelectorAll('.p-btn').forEach(b => b.classList.remove('active'));
            this.classList.add('active');
        });
    });
   
});