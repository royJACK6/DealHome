function confirmPurchase() {
    const productName = document.getElementById('productName').value;
    const productPrice = document.getElementById('productPrice').value;

    Swal.fire({
        title: 'Conferma Acquisto',
        html: `Sei sicuro di voler acquistare <strong>${productName}</strong> per <strong>${productPrice}</strong>?`,
        icon: 'question',
        showCancelButton: true,
        confirmButtonColor: '#3085d6',
        cancelButtonColor: '#d33',
        confirmButtonText: 'Sì, acquista!',
        cancelButtonText: 'Annulla'
    }).then((result) => {
        if (result.isConfirmed) {
            Swal.fire({
                title: 'Elaborazione...',
                text: 'Stiamo processando il tuo acquisto',
                allowOutsideClick: false,
                didOpen: () => { Swal.showLoading(); }
            });

            const form = document.getElementById('checkoutForm');
            const formData = new FormData(form);

            fetch(form.action, {
                method: 'POST',
                body: formData,
                headers: {
                    'X-Requested-With': 'XMLHttpRequest',
                    'RequestVerificationToken': document.querySelector('input[name="__RequestVerificationToken"]').value
                }
            })
                .then(response => response.json())
                .then(data => {
                    if (data.success) {
                        Swal.fire({
                            title: 'Successo!',
                            text: data.message,
                            icon: 'success',
                            confirmButtonText: 'OK'
                        }).then(() => {
                            window.location.href = '/Product/Details/' + form.ProductId.value;
                        });
                    } else {
                        Swal.fire({
                            title: 'Errore!',
                            text: data.message,
                            icon: 'error',
                            confirmButtonText: 'OK'
                        });
                    }
                })
                .catch(error => {
                    Swal.fire({
                        title: 'Errore!',
                        text: 'Si è verificato un errore durante l\'acquisto.',
                        icon: 'error',
                        confirmButtonText: 'OK'
                    });
                });
        }
    });
}