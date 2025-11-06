import React, { useState } from "react";
import axios from "axios";
import "bootstrap/dist/css/bootstrap.min.css";
import { useNavigate } from "react-router-dom";

const BASE_URL = "https://uretim-backend-1.onrender.com";

function App() {
  const navigate = useNavigate();

  const [isEmirleri] = useState([{ IsEmriNo: "001" }, { IsEmriNo: "002" }]);
  const [stokkodu] = useState([{ StokKod: "Mamül01" }, { StokKod: "Mamül02" }]);
  const [operasyonlar] = useState([{ Kod: "Op1" }, { Kod: "Op2" }]);
  const [operatorler] = useState([{ Isim: "Ali" }, { Isim: "Ayşe" }]);
  const [durusTipleri] = useState(["Arıza", "Malzeme", "Bakım"]);

  const [selectedIsEmri, setSelectedIsEmri] = useState(null);
  const [selectedStokkodu, setSelectedStokkodu] = useState(null);
  const [selectedOperasyon, setSelectedOperasyon] = useState(null);
  const [selectedOperator, setSelectedOperator] = useState(null);
  const [selectedDurusTipi, setSelectedDurusTipi] = useState("");

  const [planMiktar, setPlanMiktar] = useState("");
  const [gercekUretim, setGercekUretim] = useState("");
  const [durusSure, setDurusSure] = useState("");
  const [fireMiktar, setFireMiktar] = useState("");

  // Başlat butonu
  const baslatCommand = async () => {
    if (!selectedIsEmri || !selectedOperasyon || !selectedOperator) {
      return alert("İş Emri, Operasyon ve Operator seçin!");
    }

    const planValue = Number(planMiktar) || 0;
    const gercekValue = Number(gercekUretim) || 0;
    const durusValue = Number(durusSure) || 0;    // <-- yeni eklenen
    const fireValue = Number(fireMiktar) || 0;    // <-- yeni eklenen

    try {
      // /baslat endpoint’ini çağır
      const res = await axios.post(`${BASE_URL}/baslat`, {
        IsEmriNo: selectedIsEmri.IsEmriNo,
        StokKod: selectedStokkodu.StokKod,
        Operasyon: selectedOperasyon.Kod,
        Operator: selectedOperator.Isim,
        PlanMiktar: planValue,
        GercekUretim: gercekValue,
          DurusSureleri: durusValue,                 // <-- yeni eklenen
  FireMiktar: fireValue  
      });

     const kayitId = res.data.id;
     alert(`İş Emri '${selectedIsEmri.IsEmriNo}' başarıyla başlatıldı!`);
      // inputları temizle
      setSelectedIsEmri(null);
setSelectedStokkodu(null);
setSelectedOperasyon(null);
setSelectedOperator(null);
      setPlanMiktar("");
      setGercekUretim("");
      setDurusSure("");
      setFireMiktar("");
      setSelectedDurusTipi("");

      // Detay sayfasına yönlendir
      navigate(`/detay/${kayitId}`);
    } catch (err) {
      console.error(err);
      alert("Kayıt sırasında hata oluştu!");
    }
  };

  return (
//     <div className="container mt-4">
//       <h1>Üretim Takip Modulü</h1>

//       Üretim Giriş Card
//       <div className="card p-3 mb-3">
//         <h5>Üretim Giriş</h5>
// <div className="row mb-2">
//   <label className="col-4 col-form-label fw-semibold">
//     İş Emri :
//   </label>
//   <div className="col-8">
// <select
//           className="form-select mb-2"
//           value={selectedIsEmri?.IsEmriNo || ""}
//           onChange={(e) =>
//             setSelectedIsEmri(isEmirleri.find((i) => i.IsEmriNo === e.target.value))
//           }
//         >
//           <option value="">İş Emri Seç</option>
//           {isEmirleri.map((i) => (
//             <option key={i.IsEmriNo} value={i.IsEmriNo}>{i.IsEmriNo}</option>
//           ))}
//         </select>
//   </div>
//        </div> 
//        <div className="row mb-2">
//   <label className="col-4 col-form-label fw-semibold">
//     Stok Kodu :
//   </label>
//   <div className="col-8">
// <select
//           className="form-select mb-2"
//           value={selectedStokkodu?.StokKod || ""}
//           onChange={(e) =>
//             setSelectedStokkodu(stokkodu.find((k) => k.StokKod === e.target.value))
//           }
//         >
//           <option value="">StokKodu Seç</option>
//           {stokkodu.map((k) => (
//             <option key={k.StokKod} value={k.StokKod}>{k.StokKod}</option>
//           ))}
//         </select>
//   </div>
//      </div>  
//      <div className="row mb-2">
//   <label className="col-4 col-form-label fw-semibold">
//     Operasyon :
//   </label>
//   <div className="col-8">
//     <select
//           className="form-select mb-2"
//           value={selectedOperasyon?.Kod || ""}
//           onChange={(e) =>
//             setSelectedOperasyon(operasyonlar.find((o) => o.Kod === e.target.value))
//           }
//         >
//           <option value="">Operasyon Seç</option>
//           {operasyonlar.map((o) => (
//             <option key={o.Kod} value={o.Kod}>{o.Kod}</option>
//           ))}
//         </select>
//     </div> 
//          </div> 
//    <div className="row mb-2">
//   <label className="col-4 col-form-label fw-semibold">
//     Operator :
//   </label>
//   <div className="col-8">
// <select
//           className="form-select mb-2"
//           value={selectedOperator?.Isim || ""}
//           onChange={(e) =>
//             setSelectedOperator(operatorler.find((op) => op.Isim === e.target.value))
//           }
//         >
//           <option value="">Operator Seç</option>
//           {operatorler.map((op) => (
//             <option key={op.Isim} value={op.Isim}>{op.Isim}</option>
//           ))}
//         </select>
//   </div>    
// </div>
// <div className="card p-3 mb-3">


//  <div className="row mb-2">
//   <label className="col-4 col-form-label fw-semibold">
//     Planlanan Miktar :
//   </label>
//   <div className="col-8">
// <input
//           className="form-control mb-2"
//           placeholder="Planlanan Miktar"
//           value={planMiktar}
//           onChange={(e) => setPlanMiktar(e.target.value)}
//         />
//   </div>
// </div>

//  <div className="row mb-2">
//   <label className="col-4 col-form-label fw-semibold">
//     Duruş Sebebi :
//   </label>
//   <div className="col-8">
//  <select
//           className="form-select mb-2"
//           value={selectedDurusTipi}
//           onChange={(e) => setSelectedDurusTipi(e.target.value)}
//         >
//           <option value="">Duruş Nedeni Seç</option>
//           {durusTipleri.map((tip, index) => (
//             <option key={index} value={tip}>{tip}</option>
//           ))}
//         </select>

//         <input
//           className="form-control mb-2"
//           placeholder="Duruş Süresi (dk)"
//           value={durusSure}
//           onChange={(e) => setDurusSure(e.target.value)}
//         />
//   </div>
//         </div> 
      
      

       
  

//     <div className="row mb-2">
//   <label className="col-4 col-form-label fw-semibold">
//     Fire Miktar :
//   </label>
//   <div className="col-8">
//         <input
//           type="number"
//           className="form-control mb-2"
//           placeholder="Fire Miktar"
//           value={fireMiktar}
//           onChange={(e) => setFireMiktar(Number(e.target.value))}
//         />
//       </div>
//         </div>
// </div>
// </div>



<div className="container mt-4">

  <h2>Üretim Takip Modulü</h2>

  <div className="row">

    {/* SOL CARD */}
    <div className="col-6">
      <div className="card p-3 mb-3">
        <h5>Üretim Giriş</h5>

        {/* İş Emri */}
        <div className="row mb-2">
          <label className="col-4 col-form-label fw-semibold">İş Emri :</label>
          <div className="col-8">
            <select className="form-select"
              value={selectedIsEmri?.IsEmriNo || ""}
              onChange={(e)=>setSelectedIsEmri(isEmirleri.find(i=>i.IsEmriNo === e.target.value))}
            >
              <option value="">İş Emri Seç</option>
              {isEmirleri.map(i=> <option key={i.IsEmriNo} value={i.IsEmriNo}>{i.IsEmriNo}</option>)}
            </select>
          </div>
        </div>

        {/* Stok */}
        <div className="row mb-2">
          <label className="col-4 col-form-label fw-semibold">Stok Kodu :</label>
          <div className="col-8">
            <select className="form-select"
              value={selectedStokkodu?.StokKod || ""}
              onChange={(e)=>setSelectedStokkodu(stokkodu.find(k=>k.StokKod === e.target.value))}
            >
              <option value="">StokKodu Seç</option>
              {stokkodu.map(k=> <option key={k.StokKod} value={k.StokKod}>{k.StokKod}</option>)}
            </select>
          </div>
        </div>

        {/* operasyon */}
        <div className="row mb-2">
          <label className="col-4 col-form-label fw-semibold">Operasyon :</label>
          <div className="col-8">
            <select className="form-select"
              value={selectedOperasyon?.Kod || ""}
              onChange={(e)=>setSelectedOperasyon(operasyonlar.find(o=>o.Kod === e.target.value))}
            >
              <option value="">Operasyon Seç</option>
              {operasyonlar.map(o=> <option key={o.Kod} value={o.Kod}>{o.Kod}</option>)}
            </select>
          </div>
        </div>

        {/* operator */}
        <div className="row mb-2">
          <label className="col-4 col-form-label fw-semibold">Operator :</label>
          <div className="col-8">
            <select className="form-select"
              value={selectedOperator?.Isim || ""}
              onChange={(e)=>setSelectedOperator(operatorler.find(op=>op.Isim === e.target.value))}
            >
              <option value="">Operator Seç</option>
              {operatorler.map(op=> <option key={op.Isim} value={op.Isim}>{op.Isim}</option>)}
            </select>
          </div>
        </div>

      </div>
    </div>




    {/* SAĞ CARD */}
    <div className="col-6">
      <div className="card p-3 mb-3">
        <h5>Üretim Bilgi</h5>

        <div className="row mb-2">
          <label className="col-4 col-form-label fw-semibold">Planlanan :</label>
          <div className="col-8">
            <input className="form-control"
              placeholder="Planlanan Miktar"
              value={planMiktar}
              onChange={(e)=>setPlanMiktar(e.target.value)}
            />
          </div>
        </div>

        <div className="row mb-2">
          <label className="col-4 col-form-label fw-semibold">Duruş :</label>
          <div className="col-8">
            <select className="form-select mb-2"
              value={selectedDurusTipi}
              onChange={(e)=>setSelectedDurusTipi(e.target.value)}
            >
              <option value="">Duruş Nedeni Seç</option>
              {durusTipleri.map((tip,i)=><option key={i} value={tip}>{tip}</option>)}
            </select>

            <input className="form-control"
              placeholder="Duruş Süresi (dk)"
              value={durusSure}
              onChange={(e)=>setDurusSure(e.target.value)}
            />
          </div>
        </div>

        <div className="row mb-2">
          <label className="col-4 col-form-label fw-semibold">Fire :</label>
          <div className="col-8">
            <input type="number" className="form-control"
              placeholder="Fire Miktar"
              value={fireMiktar}
              onChange={(e)=>setFireMiktar(Number(e.target.value))}
            />
          </div>
        </div>

      </div>
    </div>

  </div>
<div className="text-center">
<button className="btn w-25 mb-3 fw-bold"
  style={{
    background: "linear-gradient(135deg,#0077ff,#00c6ff)",
    border:"none",
    fontSize: "18px",
    padding:"14px",
    borderRadius:"12px",
    letterSpacing:"0.5px",
    boxShadow:"0 4px 10px rgba(0,0,0,0.15)"
  }}
  onClick={baslatCommand}
>
  🚀 ÜRETİMİ BAŞLAT
       </button>
</div>
      {/* Başlat Butonu */}
      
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
  zIndex:9999 // transparan
}}>
  © 2025 Aytaç Çamurlu - Üretim Takip Sistemi - Web / Mobil / Masaüstü Entegrasyonu
</footer>
    </div>
   
  );
}

export default App;
