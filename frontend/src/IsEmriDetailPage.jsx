import React, { useEffect, useState } from "react";
import axios from "axios";
import * as XLSX from "xlsx";
import "bootstrap/dist/css/bootstrap.min.css";
import { Link } from "react-router-dom";

const BASE_URL = "https://uretim-backend-1.onrender.com";

function IsEmriDetailPage() {
  const [detaylar, setDetaylar] = useState([]);

  const fetchDetaylar = async () => {
    try {
      const res = await axios.get(`${BASE_URL}/uretimDetaylari`);
      setDetaylar(res.data);
    } catch (err) {
      console.error(err);
    }
  };

  useEffect(() => {
    fetchDetaylar();
    const interval = setInterval(fetchDetaylar, 5000);
    return () => clearInterval(interval);
  }, []);

  const kaydetBitisZamani = async (id) => {
    try {
      await axios.post(`${BASE_URL}/uretimgiris`, { id });
      fetchDetaylar();
    } catch (err) {
      console.error(err);
    }
  };

  const silKayit = async (id) => {
  if (!id) {
    console.error("silKayit çağrıldı ama id yok");
    alert("Silme hatası: id yok");
    return;
  }

  if (!window.confirm("Bu kaydı silmek istediğinize emin misiniz?")) return;

  try {
    console.log("Silme isteği gönderiliyor, id:", id);
    const res = await axios.post(`${BASE_URL}/sil`, { id });
    console.log("Sil response data:", res.data);

    // eğer backend güncel liste döndüyse onu kullan
    if (res.data && res.data.uretimDetaylari) {
      setDetaylar(res.data.uretimDetaylari);
    } else {
      // değilse yeniden çek
      await fetchDetaylar();
    }
  } catch (err) {
    console.error("silme hatası:", err.response ? err.response.data : err.message);
    alert("Silme sırasında hata: " + (err.response?.data?.message || err.message));
  }
};

  const guncelleKayit = async (id, plan, gercek, durus, fire) => {
    try {
      await axios.post(`${BASE_URL}/guncelle`, { id, PlanMiktar: plan, GercekUretim: gercek, DurusSureleri: durus, FireMiktar: fire });
      fetchDetaylar();
    } catch (err) {
      console.error(err);
    }
  };

  const exportToExcel = () => {
    const ws = XLSX.utils.json_to_sheet(detaylar);
    const wb = XLSX.utils.book_new();
    XLSX.utils.book_append_sheet(wb, ws, "Üretim Detayları");
    XLSX.writeFile(wb, "UretimDetaylari.xlsx");
  };

  return (
    <div className="container mt-4">
      <div className="d-flex justify-content-between align-items-center mb-3">
        <Link to="/" className="btn btn-secondary">Geri Dön</Link>
        <h2>İş Emri Detayları</h2>
        <button className="btn btn-success" onClick={exportToExcel}>Excel Aktar</button>
      </div>

      {detaylar.length === 0 ? (
        <p>Henüz veri yok.</p>
      ) : (
        <div className="table-responsive">
          <table className="table table-bordered table-striped">
            <thead className="table-dark">
              <tr>
                <th>İşEmriNo</th>
                <th>StokKodu</th>
                <th>Operasyon</th>
                <th>Operator</th>
                <th>Başlama Zamanı</th>
                <th>Bitiş Zamanı</th>
                <th>Plan Miktar</th>
                <th>Fire Miktar</th>
                <th>Gerçekleşen Üretim</th>
                <th>Duruş Süreleri</th>
                <th>Toplam Çalışma Süresi (dk)</th>
                <th>İşlem</th>
              </tr>
            </thead>
            <tbody>
              {detaylar.map((d) => {
                const baslama = new Date(d.BaslamaZamani);
                const bitis = d.BitisZamani ? new Date(d.BitisZamani) : new Date();
                const durus = Number(d.DurusSureleri || 0);
                const fire = Number(d.FireMiktar || 0);
                const toplamCalisma = Math.max(0, (bitis - baslama) / 60000 - durus);

                return (
                  <tr key={d.id}>
                    <td>{d.IsEmriNo}</td>
                    <td>{d.StokKod}</td>
                    <td>{d.Operasyon}</td>
                    <td>{d.Operator || "-"}</td>
                    <td>{baslama.toLocaleString()}</td>
                    <td>{d.BitisZamani ? bitis.toLocaleString() : "-"}</td>
                    <td>
                      <input
                        type="number"
                        className="form-control"
                        value={d.PlanMiktar}
                        onChange={(e) => guncelleKayit(d.id, Number(e.target.value), d.GercekUretim, durus, fire)}
                      />
                    </td>
                    <td>
                      <input
                        type="number"
                        className="form-control"
                        value={fire}
                        onChange={(e) => guncelleKayit(d.id, d.PlanMiktar, d.GercekUretim, durus, Number(e.target.value))}
                      />
                    </td>
               
                    <td>{(d.PlanMiktar) - fire}</td>
                    <td>
                      <input
                        type="number"
                        className="form-control"
                        value={durus}
                        onChange={(e) => guncelleKayit(d.id, d.PlanMiktar, d.GercekUretim, Number(e.target.value), fire)}
                      />
                    </td>
                    <td>{toplamCalisma.toFixed(2)}</td>
                    <td className="d-flex gap-1">
                      <button
                        className="btn btn-success btn-sm"
                        onClick={() => kaydetBitisZamani(d.id)}
                        disabled={d.BitisZamani !== null}
                      >
                        Bitiş
                      </button>
                      <button
                        className="btn btn-danger btn-sm"
                        onClick={() => silKayit(d.id)}
                      >
                        Sil
                      </button>
                    </td>
                  </tr>
                );
              })}
            </tbody>
          </table>
        </div>
      )}
        <footer style={{
  position:"fixed",
  bottom:0,
  left:0,
  width:"100%",
  textAlign:"center",
  padding:"6px 0",
  fontSize:"22px",
  backdropFilter:"blur(4px)",
  background:"rgba(255,255,255,0.0)",
  zIndex:9999// transparan
}}>
  © 2025 Aytaç Çamurlu - Üretim Takip Sistemi - Web / Mobil / Masaüstü Entegrasyonu
</footer>
    </div>
  );
}

export default IsEmriDetailPage;
