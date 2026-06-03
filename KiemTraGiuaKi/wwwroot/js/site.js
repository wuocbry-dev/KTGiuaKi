(() => {
  const input = document.getElementById('Image');
  const upload = document.getElementById('ImageUpload');
  const pasted = document.getElementById('PastedImageData');
  const preview = document.getElementById('imagePreview');

  if (!input || !preview) return;

  const fallback = 'https://images.unsplash.com/photo-1517694712202-14dd9538aa97?w=800&h=600&fit=crop';
  const allowedTypes = ['image/jpeg', 'image/png', 'image/gif', 'image/webp'];

  const readImage = (file, callback) => {
    if (!file || !allowedTypes.includes(file.type)) return;

    const reader = new FileReader();
    reader.addEventListener('load', () => callback(reader.result));
    reader.readAsDataURL(file);
  };

  input.addEventListener('input', () => {
    const value = input.value.trim();
    preview.src = value || fallback;

    if (pasted) pasted.value = '';
    if (upload) upload.value = '';
  });

  upload?.addEventListener('change', () => {
    const file = upload.files?.[0];
    if (!file) return;

    if (pasted) pasted.value = '';
    readImage(file, (dataUrl) => {
      preview.src = dataUrl;
    });
  });

  document.addEventListener('paste', (event) => {
    const items = Array.from(event.clipboardData?.items || []);
    const imageItem = items.find((item) => allowedTypes.includes(item.type));
    const file = imageItem?.getAsFile();

    if (!file || !pasted) return;

    event.preventDefault();
    readImage(file, (dataUrl) => {
      pasted.value = dataUrl;
      preview.src = dataUrl;
      if (upload) upload.value = '';
    });
  });

  preview.addEventListener('error', () => {
    preview.src = fallback;
  });
})();
