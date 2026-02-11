---
description: GitHub'a proje push etme rehberi
---

# GitHub'a Proje Push Etme Rehberi

Bu workflow, projenizde yaptığınız değişiklikleri GitHub'a nasıl yükleyeceğinizi adım adım gösterir.

## Ön Koşullar
- Git kurulu olmalı
- GitHub hesabınız olmalı
- Repository'niz GitHub'da oluşturulmuş olmalı

## Adımlar

### 1. Mevcut Durumu Kontrol Etme
Öncelikle hangi dosyaların değiştiğini görmek için:
```bash
git status
```
Bu komut size:
- Değiştirilmiş dosyaları (modified)
- Yeni eklenen dosyaları (untracked)
- Silinmiş dosyaları (deleted)
gösterir.

### 2. Değişiklikleri Staging Area'ya Ekleme

**Tüm değişiklikleri eklemek için:**
```bash
git add .
```

**Belirli dosyaları eklemek için:**
```bash
git add dosya1.txt dosya2.cs
```

**Belirli bir klasörü eklemek için:**
```bash
git add KlasorAdi/
```

### 3. Commit Oluşturma
Değişikliklerinizi açıklayıcı bir mesajla kaydedin:
```bash
git commit -m "Açıklayıcı commit mesajı buraya yazılır"
```

**İyi commit mesajı örnekleri:**
- `git commit -m "Harita görüntüleme özelliği eklendi"`
- `git commit -m "Video panel hatası düzeltildi"`
- `git commit -m "Firebase entegrasyonu güncellendi"`

### 4. GitHub'a Push Etme
Değişikliklerinizi GitHub'a yükleyin:
```bash
git push origin master
```

veya ana branch'iniz farklıysa:
```bash
git push origin main
```

### 5. Push Durumunu Kontrol Etme
Push işlemi başarılı olduktan sonra GitHub'da repository'nizi kontrol edin:
- https://github.com/blgyemret6334-ops/Rasat-GCS

## Hızlı Kullanım (Tüm Adımlar Birlikte)

Tüm değişiklikleri hızlıca push etmek için:
```bash
git add .
git commit -m "Değişiklikler eklendi"
git push origin master
```

## Sık Karşılaşılan Durumlar

### Yeni Bir Dosya Eklediyseniz
```bash
git add yeniDosya.cs
git commit -m "Yeni dosya eklendi: yeniDosya.cs"
git push origin master
```

### Bir Dosyayı Sildiyseniz
```bash
git add .
git commit -m "Gereksiz dosya silindi"
git push origin master
```

### Birden Fazla Değişiklik Yaptıysanız
```bash
git add .
git commit -m "Birden fazla güncelleme: harita ve video panel iyileştirmeleri"
git push origin master
```

## Push Öncesi Kontrol Listesi
- [ ] `git status` ile değişiklikleri kontrol ettiniz mi?
- [ ] Tüm gerekli dosyaları `git add` ile eklediniz mi?
- [ ] Açıklayıcı bir commit mesajı yazdınız mı?
- [ ] Push etmek istediğiniz branch'i doğru seçtiniz mi?

## Önemli Notlar

1. **İlk Push İçin:** Eğer ilk kez push ediyorsanız, GitHub kullanıcı adı ve şifrenizi (veya personal access token) girmeniz istenebilir.

2. **Conflict Durumu:** Eğer başka biri aynı dosyayı değiştirdiyse, önce `git pull` yapmanız gerekebilir:
   ```bash
   git pull origin master
   # Conflict'leri çözün
   git add .
   git commit -m "Conflict çözüldü"
   git push origin master
   ```

3. **.gitignore Dosyası:** Bazı dosyaların (örn: bin/, obj/, .vs/) GitHub'a yüklenmemesi için `.gitignore` dosyası kullanılır.

4. **Büyük Dosyalar:** 100MB'dan büyük dosyalar GitHub tarafından reddedilir. Büyük dosyalar için Git LFS kullanılmalıdır.

## Faydalı Komutlar

**Son commit'leri görmek:**
```bash
git log --oneline -5
```

**Remote repository bilgilerini görmek:**
```bash
git remote -v
```

**Belirli bir dosyanın değişikliklerini görmek:**
```bash
git diff dosya.cs
```

**Son commit'i geri almak (henüz push edilmediyse):**
```bash
git reset --soft HEAD~1
```

## Yardım Alma
Git komutları hakkında yardım almak için:
```bash
git help
git help commit
git help push
```
