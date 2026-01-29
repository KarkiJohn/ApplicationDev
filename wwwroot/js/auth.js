/* =========================
   REGISTER FUNCTION
   ========================= */
function register() {
  const usernameEl = document.getElementById("username");
  const emailEl = document.getElementById("email");
  const passwordEl = document.getElementById("password");
  const confirmPasswordEl = document.getElementById("confirmPassword");
  const errorDiv = document.getElementById("error");

  if (!usernameEl || !emailEl || !passwordEl || !confirmPasswordEl) {
    console.error("Register inputs not found in HTML");
    return;
  }

  const username = usernameEl.value.trim();
  const email = emailEl.value.trim();
  const password = passwordEl.value;
  const confirmPassword = confirmPasswordEl.value;

  errorDiv.innerText = "";

  // Client-side validation (same as React)
  if (password !== confirmPassword) {
    errorDiv.innerText = "Passwords do not match";
    return;
  }

  fetch("/api/auth/register", {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify({
      username: username,
      email: email,
      password: password,
      confirmPassword: confirmPassword
    })
  })
    .then(async res => {
      if (!res.ok) {
        const data = await res.json();
        throw new Error(data.message || "Registration failed");
      }
      return res.json();
    })
    .then(() => {
      // After successful register → go to login
      window.location.href = "login.html";
    })
    .catch(err => {
      errorDiv.innerText = err.message;
    });
}

/* =========================
   LOGIN FUNCTION
   ========================= */
function login() {
  const emailEl = document.getElementById("email");
  const passwordEl = document.getElementById("password");
  const errorDiv = document.getElementById("error");
  const loginBtn = document.getElementById("loginBtn");

  if (!emailEl || !passwordEl) {
    console.error("Login inputs not found in HTML");
    return;
  }

  const email = emailEl.value.trim();
  const password = passwordEl.value;

  errorDiv.innerText = "";

  if (loginBtn) {
    loginBtn.disabled = true;
    loginBtn.innerText = "Logging in...";
  }

  fetch("/api/auth/login", {
    method: "POST",
    headers: {
      "Content-Type": "application/json"
    },
    body: JSON.stringify({
      email: email,
      password: password
    })
  })
    .then(res => {
      if (!res.ok) {
        throw new Error("Invalid email or password");
      }
      return res.json();
    })
    .then(() => {
      // Successful login → go to journal
      window.location.href = "journal.html";
    })
    .catch(err => {
      errorDiv.innerText = err.message;
    })
    .finally(() => {
      if (loginBtn) {
        loginBtn.disabled = false;
        loginBtn.innerText = "Login";
      }
    });
}

/* =========================
   LOGOUT FUNCTION
   ========================= */
function logout() {
  fetch("/api/auth/logout", {
    method: "POST"
  })
    .then(() => {
      window.location.href = "login.html";
    });
}
