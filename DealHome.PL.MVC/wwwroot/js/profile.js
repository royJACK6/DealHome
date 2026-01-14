// Inizializzazione quando il documento è pronto
document.addEventListener('DOMContentLoaded', function () {
    initializeProfilePage();
});

function initializeProfilePage() {
    // Validazione form cambio password
    const passwordForm = document.getElementById('passwordForm');
    if (passwordForm) {
        passwordForm.addEventListener('submit', validatePasswordChange);
    }

    // Validazione form aggiungi fondi
    const addFundsForm = document.getElementById('addFundsForm');
    if (addFundsForm) {
        addFundsForm.addEventListener('submit', validateAddFunds);
    }

    // Mostra messaggi di feedback
    showFeedbackMessages();
}

// Validazione cambio password
function validatePasswordChange(e) {
    e.preventDefault();

    const oldPassword = document.getElementById('oldPassword').value;
    const newPassword = document.getElementById('newPassword').value;
    const confirmPassword = document.getElementById('confirmPassword').value;

    // Reset messaggi errore
    clearPasswordErrors();

    let isValid = true;

    // Validazione campi vuoti
    if (!oldPassword) {
        showPasswordError('oldPassword', 'Inserisci la password attuale');
        isValid = false;
    }

    if (!newPassword) {
        showPasswordError('newPassword', 'Inserisci la nuova password');
        isValid = false;
    }

    if (!confirmPassword) {
        showPasswordError('confirmPassword', 'Conferma la nuova password');
        isValid = false;
    }

    // Validazione lunghezza password
    if (newPassword && newPassword.length < 6) {
        showPasswordError('newPassword', 'La password deve essere di almeno 6 caratteri');
        isValid = false;
    }

    // Validazione corrispondenza password
    if (newPassword && confirmPassword && newPassword !== confirmPassword) {
        showPasswordError('confirmPassword', 'Le password non coincidono');
        isValid = false;
    }

    // Validazione password uguale alla vecchia
    if (oldPassword && newPassword && oldPassword === newPassword) {
        showPasswordError('newPassword', 'La nuova password deve essere diversa dalla attuale');
        isValid = false;
    }

    if (isValid) {
        // Mostra conferma prima di inviare
        if (confirm('Sei sicuro di voler cambiare la password?')) {
            this.submit();
        }
    }
}

// Validazione aggiunta fondi
function validateAddFunds(e) {
    e.preventDefault();

    const amount = document.getElementById('amount').value;
    const paymentMethod = document.getElementById('paymentMethod').value;

    // Reset messaggi errore
    clearFundsErrors();

    let isValid = true;

    if (!amount) {
        showFundsError('amount', 'Seleziona un importo');
        isValid = false;
    }

    if (!paymentMethod) {
        showFundsError('paymentMethod', 'Seleziona un metodo di pagamento');
        isValid = false;
    }

    if (isValid) {
        // Mostra riepilogo prima di procedere
        showPaymentSummary(amount, paymentMethod);
    }
}

// Mostra riepilogo pagamento
function showPaymentSummary(amount, paymentMethod) {
    const methodNames = {
        'creditcard': 'Carta di Credito',
        'paypal': 'PayPal',
        'banktransfer': 'Bonifico Bancario'
    };

    const summary = `
        <strong>Riepilogo Pagamento:</strong><br>
        Importo: €${amount},00<br>
        Metodo: ${methodNames[paymentMethod]}<br><br>
        Sei sicuro di voler procedere?
    `;

    if (confirm(summary)) {
        document.getElementById('addFundsForm').submit();
    }
}

// Mostra messaggi di feedback dal server
function showFeedbackMessages() {
    const profileUpdated = document.getElementById('profileUpdated').value === 'true';
    const passwordChanged = document.getElementById('passwordChanged').value === 'true';
    const fundsAdded = document.getElementById('fundsAdded').value === 'true';
    const passwordError = document.getElementById('passwordError').value;
    const fundsError = document.getElementById('fundsError').value;

    if (profileUpdated) {
        showAlert('success', 'Profilo aggiornato con successo!');
    }

    if (passwordChanged) {
        showAlert('success', 'Password cambiata con successo!');
        // Reset form password
        document.getElementById('passwordForm').reset();
    }

    if (fundsAdded) {
        showAlert('success', 'Fondi aggiunti con successo! Il tuo saldo è stato aggiornato.');
        // Chiudi il modal
        const modal = bootstrap.Modal.getInstance(document.getElementById('addFundsModal'));
        if (modal) modal.hide();
    }

    if (passwordError) {
        showAlert('error', passwordError);
    }

    if (fundsError) {
        showAlert('error', fundsError);
    }
}

// Funzioni helper per mostrare errori
function showPasswordError(fieldId, message) {
    const field = document.getElementById(fieldId);
    field.classList.add('is-invalid');

    let errorDiv = field.parentNode.querySelector('.invalid-feedback');
    if (!errorDiv) {
        errorDiv = document.createElement('div');
        errorDiv.className = 'invalid-feedback';
        field.parentNode.appendChild(errorDiv);
    }
    errorDiv.textContent = message;
}

function clearPasswordErrors() {
    const fields = ['oldPassword', 'newPassword', 'confirmPassword'];
    fields.forEach(fieldId => {
        const field = document.getElementById(fieldId);
        if (field) {
            field.classList.remove('is-invalid');
        }
    });
}

function showFundsError(fieldId, message) {
    const field = document.getElementById(fieldId);
    field.classList.add('is-invalid');

    let errorDiv = field.parentNode.querySelector('.invalid-feedback');
    if (!errorDiv) {
        errorDiv = document.createElement('div');
        errorDiv.className = 'invalid-feedback';
        field.parentNode.appendChild(errorDiv);
    }
    errorDiv.textContent = message;
}

function clearFundsErrors() {
    const fields = ['amount', 'paymentMethod'];
    fields.forEach(fieldId => {
        const field = document.getElementById(fieldId);
        if (field) {
            field.classList.remove('is-invalid');
        }
    });
}

// Mostra alert personalizzato
function showAlert(type, message) {
    const alertClass = type === 'success' ? 'alert-success' : 'alert-danger';
    const alertDiv = document.createElement('div');
    alertDiv.className = `alert ${alertClass} alert-dismissible fade show`;
    alertDiv.innerHTML = `
        ${message}
        <button type="button" class="btn-close" data-bs-dismiss="alert"></button>
    `;

    // Inserisce l'alert in cima alla pagina
    const container = document.querySelector('.container');
    container.insertBefore(alertDiv, container.firstChild);

    // Rimuove automaticamente dopo 5 secondi
    setTimeout(() => {
        if (alertDiv.parentNode) {
            alertDiv.remove();
        }
    }, 5000);
}

// Funzione per formattare il saldo
function formatBalance(amount) {
    return `€${parseFloat(amount).toFixed(2)}`;
}