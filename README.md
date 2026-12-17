# Dhaka Rickshaw Unity

বাংলাদেশের ঢাকার পরিবেশে তৈরি একটি ছোট Unity 3D রিকশা ড্রাইভিং গেমের সোর্স প্রজেক্ট। শহর, রাস্তা, ভবন, গাছ, ট্রাফিক, সিগন্যাল, রিকশা, যাত্রী মিশন এবং HUD C# স্ক্রিপ্ট দিয়ে রানটাইমে তৈরি হয়।

## Unity দিয়ে চালু করার নিয়ম

1. GitHub থেকে **Code → Download ZIP** দিয়ে রিপোজিটরিটি ডাউনলোড করুন, অথবা Git দিয়ে Clone করুন।
2. ZIP হলে Extract করুন।
3. Unity Hub খুলে **Add → Add project from disk** নির্বাচন করুন।
4. Extract/Clone করা `DhakaRickshawUnity` ফোল্ডারটি নির্বাচন করুন।
5. Unity Editor খুললে `Assets/Scenes/Main.unity` Scene খুলুন।
6. Play চাপুন।

**প্রস্তাবিত Unity সংস্করণ:** Unity 2022.3 LTS (ProjectVersion ফাইলে নির্দিষ্ট করা)।

## কন্ট্রোল

- **↑ / W:** সামনে চলা
- **↓ / Space:** ব্রেক
- **← / →:** বামে/ডানে ঘোরা
- **Left Shift:** Boost
- মোবাইল: স্ক্রিনে থাকা টাচ বোতাম ব্যবহার করুন।

যদি কীবোর্ড কন্ট্রোল কাজ না করে, Unity-তে **Edit → Project Settings → Player → Active Input Handling** থেকে **Both** নির্বাচন করে Editor Restart করুন।

## প্রজেক্ট কাঠামো

```
DhakaRickshawUnity/
├── Assets/
│   ├── Scenes/
│   │   └── Main.unity
│   └── Scripts/
│       ├── CameraFollow.cs
│       ├── CityBuilder.cs
│       ├── GameBootstrap.cs
│       ├── GameHud.cs
│       ├── PassengerSystem.cs
│       ├── RickshawController.cs
│       ├── TrafficCar.cs
│       └── TrafficLight.cs
├── Packages/
│   └── manifest.json
├── ProjectSettings/
│   ├── EditorBuildSettings.asset
│   └── ProjectVersion.txt
└── README.md
```

## নোট

- গেমের বেশিরভাগ অবজেক্ট প্রিমিটিভ 3D শেপ দিয়ে তৈরি; আলাদা 3D মডেল/টেক্সচার এখনো যোগ করা হয়নি।
- Unity Editor-এ খুলে Play করে পরীক্ষা করুন। এই পরিবেশে Unity Editor চালিয়ে build বা runtime test করা হয়নি।
