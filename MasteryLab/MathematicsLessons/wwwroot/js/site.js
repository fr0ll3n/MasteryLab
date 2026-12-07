(function () {
  "use strict";

  var themeKey = "ml-theme";
  var root = document.documentElement;

  function applyTheme(mode) {
    if (mode === "dark") root.setAttribute("data-theme", "dark");
    else root.removeAttribute("data-theme");
  }

  function currentTheme() {
    return root.getAttribute("data-theme") === "dark" ? "dark" : "light";
  }

  function syncThemeButton() {
    var btn = document.getElementById("themeToggle");
    if (!btn) return;
    var dark = currentTheme() === "dark";
    btn.textContent = dark ? "Светла" : "Тъмна";
    btn.setAttribute("aria-pressed", dark ? "true" : "false");
  }

  // Theme: saved choice, else system preference
  var saved = null;
  try { saved = localStorage.getItem(themeKey); } catch (e) { /* ignore */ }
  if (saved === "dark" || saved === "light") {
    applyTheme(saved);
  } else if (window.matchMedia && window.matchMedia("(prefers-color-scheme: dark)").matches) {
    applyTheme("dark");
  }

  function onReady(fn) {
    if (document.readyState === "loading") document.addEventListener("DOMContentLoaded", fn);
    else fn();
  }

  onReady(function () {
    syncThemeButton();

    var themeBtn = document.getElementById("themeToggle");
    if (themeBtn) {
      themeBtn.addEventListener("click", function () {
        var next = currentTheme() === "dark" ? "light" : "dark";
        applyTheme(next);
        try { localStorage.setItem(themeKey, next); } catch (e) { /* ignore */ }
        syncThemeButton();
      });
    }

    // Header shadow after a little scroll
    var header = document.querySelector(".site-header");
    if (header) {
      var onScroll = function () {
        if (window.scrollY > 8) header.classList.add("is-scrolled");
        else header.classList.remove("is-scrolled");
      };
      onScroll();
      window.addEventListener("scroll", onScroll, { passive: true });
    }

    // Auto-hide success alerts after a few seconds (errors stay)
    document.querySelectorAll(".alert-success").forEach(function (el) {
      setTimeout(function () {
        el.style.transition = "opacity 0.3s ease";
        el.style.opacity = "0";
        setTimeout(function () {
          if (el.parentNode) el.parentNode.removeChild(el);
        }, 320);
      }, 4500);
    });

    // Booking hour chips: mark selected
    document.querySelectorAll(".hour-chip").forEach(function (label) {
      label.addEventListener("click", function () {
        document.querySelectorAll(".hour-chip").forEach(function (x) {
          x.classList.remove("active");
        });
        label.classList.add("active");
        var input = label.querySelector('input[type="radio"]');
        if (input) input.checked = true;
      });
    });

    // Confirm dangerous forms if they have data-confirm
    document.querySelectorAll("form[data-confirm]").forEach(function (form) {
      form.addEventListener("submit", function (ev) {
        var msg = form.getAttribute("data-confirm") || "Are you sure?";
        if (!window.confirm(msg)) ev.preventDefault();
      });
    });

    // External links: open in new tab if marked
    document.querySelectorAll('a[href^="http"]').forEach(function (a) {
      try {
        if (a.hostname && a.hostname !== window.location.hostname && !a.target) {
          // leave default — don't force all external links
        }
      } catch (e) { /* ignore */ }
    });
  });
})();
