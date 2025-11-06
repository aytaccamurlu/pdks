// app/_layout.tsx
import React from 'react';
import { Ionicons } from '@expo/vector-icons'; // Expo Icons
import { View, Text } from 'react-native';
import { Tabs } from "expo-router";


export default function TabLayout() {
  return (
     <View style={{ flex:1 }}> 
<Tabs
      screenOptions={({ route }) => ({
        headerShown: false,
        tabBarIcon: ({ color, size }) => {
          let iconName: keyof typeof Ionicons.glyphMap;

          if (route.name === 'index') {
            iconName = 'home-outline';
          } else if (route.name === 'IsEmriDetailPage') {
            iconName = 'list-outline';
          } else {
            iconName = 'ellipse-outline';
          }

          return <Ionicons name={iconName} size={size} color={color} />;
        },
        tabBarActiveTintColor: 'tomato',
        tabBarInactiveTintColor: 'gray',
        tabBarStyle: {
      height: 60,
      paddingBottom: 6,
      paddingTop: 6
    },
      })}
    >
      <Tabs.Screen name="index" options={{ title: "Ana Sayfa" }} />
      <Tabs.Screen name="IsEmriDetailPage" options={{ title: "Detay" }} />

   </Tabs>
      <Text style={{textAlign:"center", fontSize:15, padding:4, color:"#555"}}>
     © 2025 Aytaç Çamurlu • Web • Mobil • Masaüstü Entegrasyonu
   </Text>
    </View> 
  );
}
