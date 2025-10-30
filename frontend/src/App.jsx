import { useState, useEffect } from "react";
import "bootstrap/dist/css/bootstrap.min.css";

const BASE_URL = "http://localhost:3000";

function PDKSModule() {
  const [personel, setPersonel] = useState([]);
  const [isim, setIsim] = useState("");
  const [departman, setDepartman] = useState("");
  const [filter, setFilter] = useState("");

  useEffect(() => {
    fetchPersonel();
  }, []);

  const fetchPersonel = async () => {
    try {
      const res = await fetch(`${BASE_URL}/personeller`);
      const data = await res.json();
      setPersonel(data);
    } catch (err) {
      console.error("Fetch error:", err);
      console.warn("Fetch error:", err);
    }
  };

  const addPersonel = async (e) => {
    e.preventDefault();
    if (!isim || !departman) return;

    const yeniPersonel = {
      isim,
      departman,
      girisSaati: new Date().toLocaleTimeString(),
      cikisSaati: "",
    };

    try {
      const res = await fetch(`${BASE_URL}/personeller`, {
        method: "POST",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(yeniPersonel),
      });
      const data = await res.json();
      setPersonel([...personel, data]);
      setIsim("");
      setDepartman("");
    } catch (err) {
      console.error("Post error:", err);
    }
  };

  const deletePersonel = async (id) => {
      if (!id) {
    console.warn("Geçersiz ID:", id);
    return;
  }
    try {
      const res = await fetch(`${BASE_URL}/personeller/${id}`, { method: "DELETE" });
    if (!res.ok) {
      console.error("Delete failed", res.status);
      return;
    }
    setPersonel(prev => prev.filter(p => p.id !== id));
    } catch (err) {
      console.error("Delete error:", err);
    }
  };

  const cikisYap = async (p) => {
    try {
      const updatedPersonel = { ...p, cikisSaati: new Date().toLocaleTimeString() };
      await fetch(`${BASE_URL}/personeller/${p.id}`, {
        method: "PUT",
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(updatedPersonel),
      });
      setPersonel(personel.map((item) => (item.id === p.id ? updatedPersonel : item)));
    } catch (err) {
      console.error("Update error:", err);
    }
  };

  const filteredPersonel = personel.filter(
    (p) =>
      p.isim.toLowerCase().includes(filter.toLowerCase()) ||
      p.departman.toLowerCase().includes(filter.toLowerCase())
  );

  return (
    <div className="container mt-5">
      <h1 className="mb-4 text-center">PDKS - Personel Takip Sistemi</h1>

      {/* Filtreleme */}
      <input
        type="text"
        value={filter}
        onChange={(e) => setFilter(e.target.value)}
        placeholder="İsim veya Departman Ara"
        className="form-control mb-3"
      />

      {/* Personel Ekleme */}
      <form onSubmit={addPersonel} className="d-flex gap-2 mb-4">
        <input
          type="text"
          value={isim}
          onChange={(e) => setIsim(e.target.value)}
          placeholder="Personel İsmi"
          className="form-control"
          required
        />
        <input
          type="text"
          value={departman}
          onChange={(e) => setDepartman(e.target.value)}
          placeholder="Departman"
          className="form-control"
          required
        />
        <button type="submit" className="btn btn-success">
          Ekle
        </button>
      </form>

      {/* Personel Listesi */}
      <div className="d-flex flex-column gap-3">
        {filteredPersonel.map((p) => (
          <div
            key={p.id}
            className="card shadow-sm hover-shadow"
            style={{ transition: "0.3s" }}
          >
            <div className="card-body d-flex justify-content-between align-items-center">
              <div>
                <strong>{p.isim}</strong> - {p.departman} <br />
                Giriş: {p.girisSaati} | Çıkış: {p.cikisSaati || "-"}
              </div>
              <div className="d-flex gap-2">
                {!p.cikisSaati && (
                  <button
                    className="btn btn-sm btn-warning"
                    onClick={() => cikisYap(p)}
                  >
                    Çıkış Yap
                  </button>
                )}
                <button
                  className="btn btn-sm btn-danger"
                  onClick={() => deletePersonel(p.id)}
                >
                  Sil
                </button>
              </div>
            </div>
          </div>
        ))}
      </div>

      <style>{`
        .hover-shadow:hover {
          transform: translateY(-3px);
          box-shadow: 0 6px 12px rgba(0,0,0,0.15) !important;
        }
        input:focus {
          box-shadow: 0 0 5px rgba(0, 123, 255, 0.7);
          border-color: #007bff;
        }
      `}</style>
    </div>
  );
}

export default PDKSModule;
