 function showDesign(designNumber) {
        // Hide all designs
        document.querySelectorAll('.login-container').forEach(container => {
            container.style.display = 'true';
        });

    // Show selected design
    document.querySelector('.design-' + designNumber).style.display = 'block';

            // Update active button
            document.querySelectorAll('.design-btn').forEach(btn => {
        btn.classList.remove('active');
            });
    document.querySelectorAll('.design-btn')[designNumber - 1].classList.add('active');
        }

    function togglePassword(inputId) {
            const input = document.getElementById(inputId);
    const bgc = document.getElementById('password2');
    const icon = input.nextElementSibling.querySelector('i');

    if (input.type === 'password') {
        input.type = 'text';
    icon.classList.remove('fa-eye');
    icon.classList.add('fa-eye-slash');
    bgc.style.backgroundColor = rgba(250, 207, 197, 0.5);
            } else {
        input.type = 'password';
    icon.classList.remove('fa-eye-slash');
    icon.classList.add('fa-eye');
            }
        }

    document.querySelector('.btn-login').addEventListener('click', function(event) {
        event.preventDefault();  // Prevent default for validation

    const emailInput = document.getElementById('email2');
    const passwordInput = document.getElementById('password2');

    const emailError = document.getElementById('email2-error');
    const passwordError = document.getElementById('password2-error');

    const emailPattern = /^[^\s@]+@[^\s@]+\.[^\s@]+$/;

    let valid = true;

    // Clear previous errors
    emailError.textContent = '';
    emailError.classList.remove('show');

    passwordError.textContent = '';
    passwordError.classList.remove('show');

    if (!emailPattern.test(emailInput.value)) {
        emailError.textContent = 'Please enter a valid email address[(@)(.com)].';
    emailError.classList.add('show');
    valid = false;
        }

    if (passwordInput.value.length < 8) {
        passwordError.textContent = 'Password must be at least 8 characters long.';
    passwordError.classList.add('show');
    valid = false;
        }
    });



    // Initialize with first design visible
    document.addEventListener('DOMContentLoaded', function() {
        showDesign(2);
        });
