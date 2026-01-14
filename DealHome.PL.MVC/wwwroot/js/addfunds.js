document.addEventListener('DOMContentLoaded', function () {
    const amountInput = document.getElementById('amount');

    amountInput.addEventListener('input', function () {
        if (this.value < 0) {
            this.value = Math.abs(this.value);
        }
    });

    const successMessage = document.getElementById('successMessage')?.value;
    const errorMessage = document.getElementById('errorMessage')?.value;

    if (successMessage) {
        Swal.fire({
            title: 'Successo!',
            text: successMessage,
            icon: 'success',
            confirmButtonText: 'OK'
        }).then(() => {
            document.getElementById('successMessage').value = '';
        });
    }

    if (errorMessage) {
        Swal.fire({
            title: 'Errore!',
            text: errorMessage,
            icon: 'error',
            confirmButtonText: 'OK'
        }).then(() => {
            document.getElementById('errorMessage').value = '';
        });
    }
});