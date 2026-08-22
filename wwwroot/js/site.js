document.addEventListener('DOMContentLoaded', function () {
    // Favorite toggle click handling
    const favButtons = document.querySelectorAll('.btn-favorite-toggle');
    favButtons.forEach(btn => {
        btn.addEventListener('click', function (e) {
            e.preventDefault();
            const jobId = this.dataset.jobId;
            const tokenInput = document.querySelector('input[name="__RequestVerificationToken"]');
            const token = tokenInput ? tokenInput.value : '';

            fetch('/Favorite/Toggle', {
                method: 'POST',
                headers: {
                    'Content-Type': 'application/x-www-form-urlencoded'
                },
                body: `jobId=${encodeURIComponent(jobId)}&__RequestVerificationToken=${encodeURIComponent(token)}`
            })
            .then(res => res.json())
            .then(data => {
                if (data.success) {
                    const icon = this.querySelector('i');
                    if (data.isFavorite) {
                        icon.classList.remove('bi-bookmark');
                        icon.classList.add('bi-bookmark-fill', 'text-danger');
                    } else {
                        icon.classList.remove('bi-bookmark-fill', 'text-danger');
                        icon.classList.add('bi-bookmark');
                    }
                }
            })
            .catch(err => console.error(err));
        });
    });
});
