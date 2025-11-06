import React, { useState } from "react";
import { View, Text, TextInput, Button, ScrollView, StyleSheet, Alert } from "react-native";
import { useRouter } from 'expo-router';
import { Picker } from '@react-native-picker/picker';
import axios from "axios";

const BASE_URL = "https://uretim-backend-1.onrender.com";

export default function HomePage() {
const router = useRouter();

  const [isEmirleri] = useState([{ IsEmriNo: "001" }, { IsEmriNo: "002" }]);
  const [stokkodu] = useState([{ StokKod: "Mamül01" }, { StokKod: "Mamül02" }]);
  const [operasyonlar] = useState([{ Kod: "Op1" }, { Kod: "Op2" }]);
  const [operatorler] = useState([{ Isim: "Ali" }, { Isim: "Ayşe" }]);

  const [selectedIsEmri, setSelectedIsEmri] = useState("");
  const [selectedStokkodu, setSelectedStokkodu] = useState("");
  const [selectedOperasyon, setSelectedOperasyon] = useState("");
  const [selectedOperator, setSelectedOperator] = useState("");
  const [planMiktar, setPlanMiktar] = useState("");
  const [durusSure, setDurusSure] = useState("");
const [fireMiktar, setFireMiktar] = useState("");

  const baslatCommand = async () => {
    if (!selectedIsEmri || !selectedOperasyon || !selectedOperator|| !selectedStokkodu) {
      return Alert.alert("Uyarı", "İş Emri,Stokkodu, Operasyon ve Operator seçin!");
    }

    try {
       const res =await axios.post(`${BASE_URL}/baslat`, {
        IsEmriNo: selectedIsEmri,
        StokKod: selectedStokkodu,
        Operasyon: selectedOperasyon,
        Operator: selectedOperator,
        PlanMiktar: Number(planMiktar) || 0,
          DurusSureleri: Number(durusSure) || 0,
  FireMiktar: Number(fireMiktar) || 0,
      });

    const kayitId = res.data.id;
   Alert.alert("Bilgi", `İş Emri '${selectedIsEmri}' başarıyla başlatıldı! ✅`);

   setPlanMiktar("");
   setDurusSure("");
   setFireMiktar("");
   setSelectedIsEmri("");
setSelectedStokkodu("");
setSelectedOperasyon("");
setSelectedOperator("");
router.push({
  pathname: '/(tabs)/IsEmriDetailPage',
  params: { id: kayitId }
});
    } catch (err) {
      console.error(err);
      Alert.alert("Hata", "Kayıt sırasında hata oluştu!");
    }
  };

  return (
    <View style={styles.container}>
      <Text style={styles.title}>Üretim Takip</Text>
<View style={{ flexDirection: 'row', alignItems: 'center', padding: 2}}>
<Text style={{ marginRight: 10 , width: 100 }}>İş Emri:</Text>
      <Picker selectedValue={selectedIsEmri} onValueChange={setSelectedIsEmri} style={{ flex: 1,width:150, height: 50 }} >
        <Picker.Item label="Seçiniz..." value="" />
        {isEmirleri.map(i => <Picker.Item key={i.IsEmriNo} label={i.IsEmriNo} value={i.IsEmriNo} />)}
      </Picker>
      </View>
      <View style={{ flexDirection: 'row', alignItems: 'center', padding: 2 }}>
<Text style={{ marginRight: 10, width: 100 }}>Stok Kodu:</Text>
      <Picker selectedValue={selectedStokkodu} onValueChange={setSelectedStokkodu} style={{ flex: 1, height: 50 }}>
        <Picker.Item label="Seçiniz..." value="" />
        {stokkodu.map(k => <Picker.Item key={k.StokKod} label={k.StokKod} value={k.StokKod} />)}
      </Picker>
      </View>
<View style={{ flexDirection: 'row', alignItems: 'center', padding: 2 }}>
<Text style={{ marginRight: 10, width: 100 }}>Operasyon:</Text>
      <Picker selectedValue={selectedOperasyon} onValueChange={setSelectedOperasyon} style={{ flex: 1, height: 50 }}>
        <Picker.Item label="Seçiniz..." value="" />
        {operasyonlar.map(o => <Picker.Item key={o.Kod} label={o.Kod} value={o.Kod} />)}
      </Picker>
</View>
      
<View style={{ flexDirection: 'row', alignItems: 'center', padding: 2 }}>
<Text style={{ marginRight: 10, width: 100 }}>Operator:</Text>
      <Picker selectedValue={selectedOperator} onValueChange={setSelectedOperator} style={{ flex: 1, height: 50 }}>
        <Picker.Item label="Seçiniz..." value="" />
        {operatorler.map(op => <Picker.Item key={op.Isim} label={op.Isim} value={op.Isim} />)}
      </Picker>
</View>
      
      <View style={{ flexDirection: 'row', alignItems: 'center', padding: 5 }}>
<Text style={{ marginRight: 10 }}>Planlanan Miktar:</Text>
      <TextInput
        style={{ ...styles.input,width:100,  height: 35 }}
        placeholder="Miktar Girin..."
        keyboardType="numeric"
        value={planMiktar}
        onChangeText={setPlanMiktar}
       
      />
      </View>

      <View style={{ flexDirection: 'row', alignItems: 'center', padding: 5 }}>
<Text style={{ marginRight: 10 }}>Duruş Süresi:</Text>
<TextInput
  style={{ ...styles.input, width:100, left:25,  height: 35 }}
  keyboardType="numeric"
  placeholder="Süresi Girin..."
  value={durusSure}
  onChangeText={setDurusSure}
/>
   </View>
   <View style={{ flexDirection: 'row', alignItems: 'center', padding: 5 ,marginBottom:20}}>
        <Text style={{ marginRight: 10 }}>Fire Miktarı:</Text>
        <TextInput
          style={{ ...styles.input, width:100, left:35, height: 35 }}
          keyboardType="numeric"
          placeholder="Miktar Girin..."
          value={fireMiktar}
          onChangeText={setFireMiktar}
        />
      </View>
      
       
     <View style={styles.buttonContainer}>
        <Button title="Üretim Başlat" onPress={baslatCommand} color="#4CAF50" />
      </View>
  

    </View>
  );
}

const styles = StyleSheet.create({
  container: { flex: 1, padding: 8, backgroundColor: "#ffffffff"},
   buttonContainer: {
    alignSelf: "center", // Buton sola yaslanır
    width: 150,           // İstersen tam genişlik yapabilirsin
  },
  row: {
    flexDirection: "row",
    alignItems: "center",
    marginBottom: 20, // Button ile arada boşluk
  },
  label: {
    marginRight: 20,
    width: 100,
  },
  title: { fontSize: 22, fontWeight: "bold", marginBottom: 3 ,marginTop:25 },
  input: { borderWidth: 1, borderColor: "#ccc", borderRadius: 4, padding: 6, marginVertical: 4, height: 34   },
});
