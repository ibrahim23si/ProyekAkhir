// Pesan bawaan jQuery Validation dalam Bahasa Indonesia (Tugas 15.6, temuan Black Box T018).
// Dipakai untuk aturan yang dibaca dari atribut HTML (mis. min="0", step="0.01") yang tidak punya pesan sendiri.
// Pesan dari model (DataAnnotations, mis. "Gross wajib diisi.") tetap dipakai apa adanya.
(function ($) {
    if (!$ || !$.validator) {
        return;
    }

    $.extend($.validator.messages, {
        required: 'Isian ini wajib diisi.',
        remote: 'Isian ini perlu diperbaiki.',
        email: 'Masukkan alamat email yang valid.',
        url: 'Masukkan alamat web yang valid.',
        date: 'Masukkan tanggal yang valid.',
        dateISO: 'Masukkan tanggal yang valid (ISO).',
        number: 'Masukkan angka yang valid.',
        digits: 'Hanya boleh berisi angka.',
        equalTo: 'Masukkan nilai yang sama lagi.',
        maxlength: $.validator.format('Maksimal {0} karakter.'),
        minlength: $.validator.format('Minimal {0} karakter.'),
        rangelength: $.validator.format('Panjang isian antara {0} dan {1} karakter.'),
        range: $.validator.format('Masukkan nilai antara {0} dan {1}.'),
        max: $.validator.format('Nilai tidak boleh lebih dari {0}.'),
        min: $.validator.format('Nilai tidak boleh kurang dari {0}.'),
        step: $.validator.format('Masukkan nilai kelipatan {0}.')
    });
})(window.jQuery);
