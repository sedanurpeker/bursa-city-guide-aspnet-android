// Yüklenemeyen fotoğrafların yerine hazır görseli gösterir.
document.addEventListener('error', function (e) {
    var img = e.target;
    var yedek = document.body.getAttribute('data-gorsel-yok');
    if (img.tagName === 'IMG' && yedek && !img.dataset.yedek) {
        img.dataset.yedek = '1';
        img.src = yedek;
    }
}, true);

// İlçe tablosunda arama ve sıralama yapar.
document.addEventListener('DOMContentLoaded', function () {
    var tablo = document.getElementById('ilceler');
    if (!tablo) {
        return;
    }

    var govde = tablo.tBodies[0];
    var satirlar = Array.prototype.slice.call(govde.rows);
    var arama = document.getElementById('ilce-ara');
    var sonucYok = document.getElementById('sonuc-yok');

    arama.addEventListener('input', function () {
        var aranan = arama.value.trim().toLocaleLowerCase('tr');
        var bulunan = 0;
        satirlar.forEach(function (satir) {
            var uygun = satir.cells[0].textContent.toLocaleLowerCase('tr').indexOf(aranan) !== -1;
            satir.hidden = !uygun;
            bulunan += uygun ? 1 : 0;
        });
        sonucYok.hidden = bulunan > 0;
    });

    tablo.querySelectorAll('.sirala').forEach(function (dugme) {
        dugme.addEventListener('click', function () {
            var baslik = dugme.parentNode;
            var sutun = baslik.cellIndex;
            var artan = baslik.getAttribute('aria-sort') !== 'ascending';

            tablo.querySelectorAll('th').forEach(function (th) {
                th.removeAttribute('aria-sort');
            });
            baslik.setAttribute('aria-sort', artan ? 'ascending' : 'descending');

            satirlar.sort(function (a, b) {
                var x = a.cells[sutun];
                var y = b.cells[sutun];
                var fark = sutun === 0
                    ? x.textContent.trim().localeCompare(y.textContent.trim(), 'tr')
                    : Number(x.dataset.deger) - Number(y.dataset.deger);
                return artan ? fark : -fark;
            });
            satirlar.forEach(function (satir) {
                govde.appendChild(satir);
            });
        });
    });
});
