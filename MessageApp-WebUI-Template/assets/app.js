// MessageApp — yalnızca küçük arayüz etkileşimleri. İş mantığı sunucuda (MVC → API).
// data-demo="true" olan formlar statik önizlemede gönderilmez; Razor'a aktarırken bu özniteliği kaldır.
(function () {
  'use strict';

  // Statik önizlemede formları gönderme
  document.querySelectorAll('form[data-demo="true"]').forEach(function (form) {
    form.addEventListener('submit', function (e) { e.preventDefault(); });
  });

  // Yıldız: önizlemede görsel geçiş. Gerçekte POST /Mail/Star/{id} formu gönderilir.
  document.querySelectorAll('.ma-star-btn').forEach(function (btn) {
    btn.addEventListener('click', function () {
      var on = btn.classList.toggle('is-on');
      btn.setAttribute('aria-pressed', on ? 'true' : 'false');
      btn.setAttribute('aria-label', on ? 'Yıldızı kaldır' : 'Yıldızla');
      var icon = btn.querySelector('.bi');
      if (icon) { icon.className = on ? 'bi bi-star-fill' : 'bi bi-star'; }
    });
  });

  // Profil fotoğrafı önizleme
  var photo = document.getElementById('ProfilePhoto');
  if (photo) {
    photo.addEventListener('change', function () {
      var file = photo.files && photo.files[0];
      var target = document.getElementById('photoPreview');
      if (!file || !target) return;
      var img = document.createElement('img');
      img.className = 'ma-avatar xl';
      img.alt = 'Seçilen profil fotoğrafı';
      img.src = URL.createObjectURL(file);
      target.replaceWith(img);
      img.id = 'photoPreview';
    });
  }

  // Şifre göster/gizle
  document.querySelectorAll('[data-toggle-password]').forEach(function (btn) {
    btn.addEventListener('click', function () {
      var input = document.getElementById(btn.getAttribute('data-toggle-password'));
      if (!input) return;
      var show = input.type === 'password';
      input.type = show ? 'text' : 'password';
      btn.setAttribute('aria-label', show ? 'Şifreyi gizle' : 'Şifreyi göster');
      btn.querySelector('.bi').className = show ? 'bi bi-eye-slash' : 'bi bi-eye';
    });
  });

  // Silme onay modalı: tetikleyen düğmedeki hedef adı ve form action'ı modala taşınır
  var confirmModal = document.getElementById('confirmDeleteModal');
  if (confirmModal) {
    confirmModal.addEventListener('show.bs.modal', function (e) {
      var trigger = e.relatedTarget;
      if (!trigger) return;
      var name = trigger.getAttribute('data-name');
      var action = trigger.getAttribute('data-action');
      var nameEl = confirmModal.querySelector('[data-slot="name"]');
      if (nameEl && name) nameEl.textContent = name;
      var form = confirmModal.querySelector('form');
      if (form && action) form.setAttribute('action', action);
    });
  }
  // Roller modalı: tetikleyen düğmenin kullanıcı adı, action'ı ve mevcut rolleri
  var rolesModal = document.getElementById('rolesModal');
  if (rolesModal) {
    rolesModal.addEventListener('show.bs.modal', function (e) {
      var t = e.relatedTarget;
      if (!t) return;
      var roles = (t.getAttribute('data-roles') || '').split(',');
      var nameEl = rolesModal.querySelector('[data-slot="name"]');
      if (nameEl) nameEl.textContent = t.getAttribute('data-name') || '';
      var form = rolesModal.querySelector('form');
      if (form && t.getAttribute('data-action')) form.setAttribute('action', t.getAttribute('data-action'));
      rolesModal.querySelectorAll('input[name="Roles"]').forEach(function (box) {
        box.checked = roles.indexOf(box.value) !== -1;
      });
    });
  }
})();
