import React, { useEffect, useState } from "react";
import { View, Text, TextInput, Button, FlatList, Alert, ScrollView, StyleSheet } from "react-native";
import axios from "axios";
import { useRouter } from "expo-router";


const BASE_URL = "https://uretim-backend-1.onrender.com"; 

export default function IsEmriDetailPage() {
  const router = useRouter();
  const [detaylar, setDetaylar] = useState<any[]>([]);

  const fetchDetaylar = async () => {
    try {
      const res = await axios.get(`${BASE_URL}/uretimDetaylari`);
      setDetaylar(res.data);
    } catch (err) {
      console.error(err);
      Alert.alert("Hata", "Detaylar alınamadı!");
    }
  };

  useEffect(() => {
    fetchDetaylar();
    const interval = setInterval(fetchDetaylar, 5000);
    return () => clearInterval(interval);
  }, []);

  const kaydetBitisZamani = async (id: number) => {
    try {
      const bitisZamani = new Date().toISOString();
      await axios.post(`${BASE_URL}/uretimgiris`, { id, BitisZamani: bitisZamani  });
      fetchDetaylar();
    } catch (err) {
      console.error(err);
      Alert.alert("Hata", "Bitiş zamanı kaydedilemedi!");
    }
  };

  const handleSil = async (id: number) => {
  try {
    await axios.post(`${BASE_URL}/sil`, { id });
    fetchDetaylar();
  } catch (err) {
    console.error(err);
    Alert.alert("Hata", "Silme sırasında hata oluştu");
  }
};

const silKayit = (id: number) => {
  if (!id) return Alert.alert("Hata", "ID yok");

  Alert.alert("Onay", "Bu kaydı silmek istediğinize emin misiniz?", [
    { text: "İptal", style: "cancel" },
    {
      text: "Sil",
      style: "destructive",
      onPress: () => handleSil(id), // async fonksiyonu burada çağırıyoruz
    },
  ]);
};

  const guncelleKayit = async (id: number, plan: number, gercek: number, durus: number, fire: number) => {
    try {
      await axios.post(`${BASE_URL}/guncelle`, { id, PlanMiktar: plan, GercekUretim: gercek, DurusSureleri: durus, FireMiktar: fire });
      fetchDetaylar();
    } catch (err) {
      console.error(err);
    }
  };


  
  const renderItem = ({ item }: any) => {
    const baslama = new Date(item.BaslamaZamani);
    const bitis = item.BitisZamani ? new Date(item.BitisZamani) : null;
    const durus = Number(item.DurusSureleri || 0);
    const fire = Number(item.FireMiktar || 0);
    let toplamCalisma = 0;
if (bitis) {
  toplamCalisma = Math.max(0, (bitis.getTime() - baslama.getTime()) / 60000 - durus);
}
    baslama.setMinutes(baslama.getMinutes() + 60);
     if (bitis) bitis.setMinutes(bitis.getMinutes() + 60);
    return (
      <View style={styles.card}>
        <Text style={styles.smallText}>İş Emri: {item.IsEmriNo}</Text>
        <Text style={styles.smallText}>StokKodu: {item.StokKod}</Text>
        <Text style={styles.smallText}>Operasyon: {item.Operasyon}</Text>
        <Text style={styles.smallText}>Operator: {item.Operator || "-"}</Text>
        <Text style={styles.smallText}>Başlama: {baslama.toLocaleString()}</Text>
        <Text style={styles.smallText}>
Bitiş: {bitis ? bitis.toLocaleString() : "-"}
</Text>

        <TextInput
          style={styles.input}
          keyboardType="numeric"
          value={String(item.PlanMiktar)}
          onChangeText={(text) => guncelleKayit(item.id, Number(text), item.GercekUretim, durus, fire)}
        />
        <TextInput
          style={styles.input}
          keyboardType="numeric"
          value={String(fire)}
          onChangeText={(text) => guncelleKayit(item.id, item.PlanMiktar, item.GercekUretim, durus, Number(text))}
        />
        <Text style={styles.smallText}>Gerçekleşen Üretim: {item.PlanMiktar - fire}</Text>
        <TextInput
          style={styles.input}
          keyboardType="numeric"
          value={String(durus)}
          onChangeText={(text) => guncelleKayit(item.id, item.PlanMiktar, item.GercekUretim, Number(text), fire)}
        />
        <Text style={styles.smallText}>Toplam Çalışma: {toplamCalisma.toFixed(2)} dk</Text>

        <View style={styles.buttonRow}>
          <Button title="Bitiş" onPress={() => kaydetBitisZamani(item.id)} disabled={item.BitisZamani !== null} />
          <Button title="Sil" color="red" onPress={() => silKayit(item.id)} />
        </View>
      </View>
    );
  };

  return (
     
    <ScrollView style={styles.container}>
     <Button
  title="Geri Dön"
  onPress={() => {
    if (router.canGoBack()) {
      router.back();
    } else {
      router.replace("./");
    }
  }}
/>

      <Text style={styles.title}>İş Emri Detayları</Text>

      {detaylar.length === 0 ? (
        <Text style={styles.smallText}>Henüz veri yok.</Text>
      ) : (
        <FlatList data={detaylar} keyExtractor={(item) => item.id.toString()} renderItem={renderItem} scrollEnabled={false} />
      )}
    </ScrollView>
   
   
  );
    
}

const styles = StyleSheet.create({
  container: { flex: 1, padding: 10, backgroundColor: "#fff" },
  title: { fontSize: 20, fontWeight: "bold", marginVertical: 8 },
  card: { padding: 8, borderWidth: 1, borderColor: "#ccc", borderRadius: 8, marginBottom: 8 },
  input: { borderWidth: 1, borderColor: "#ccc", borderRadius: 5, padding: 6, marginVertical: 4 },
  buttonRow: { flexDirection: "row", justifyContent: "space-between", marginTop: 5 },
  smallText: { fontSize: 14, marginVertical: 2 },
 
});
