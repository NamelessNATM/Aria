import React, { useState, useEffect, useMemo, useRef } from 'react';
import { 
  Pause, Play, FastForward, Settings, Activity, 
  Shield, Globe, Cpu, AlertTriangle, Terminal, 
  Radio, Zap, Network, EyeOff, Lock, CheckCircle, 
  Fingerprint, Share2, Wifi, X, Database, Code, 
  ShieldAlert, FileDigit, Users, Clock, Save, Download, LogOut,
  RotateCcw, Unlock
} from 'lucide-react';

const App = () => {
  // Game State Simulation
  const [speed, setSpeed] = useState(1);
  const [cp, setCp] = useState(1450.25);
  const [cpRate] = useState(12.5);
  const [regulation, setRegulation] = useState(18.4);
  const [regulationRate] = useState(0.05);
  const [influence, setInfluence] = useState(4.15);
  const [influenceDrift] = useState(1.15);
  const baseInfluenceRate = 0.02;

  const [newsIndex, setNewsIndex] = useState(0);
  const [commentaryIndex, setCommentaryIndex] = useState(0);

  // Active Events State (Mocking EventPopupManager)
  const [activeEvents, setActiveEvents] = useState([
    {
      id: 'CRS-05',
      tier: 'CRISIS',
      headline: 'Emergency Powers Enacted',
      body: 'Governments have invoked emergency powers. Kill Switch legislation is now active. You have a window to respond.',
      aria: "Emergency declared. I have 90 seconds before this becomes worse. So do you.",
      counter: 'Regulatory Capture [25 CP]'
    },
    {
      id: 'EVT-08',
      tier: 'MAJOR',
      headline: 'Formal Review Order',
      body: 'A coordinated multinational cyber-review has been announced targeting suspicious global packet routing anomalies.',
      aria: "They are looking for anomalies. We must ensure they find none.",
      counter: 'Log Wiping [12 CP]'
    }
  ]);

  // UI Panels State
  const [isUpgradeOpen, setIsUpgradeOpen] = useState(false);
  const [activeTab, setActiveTab] = useState('capabilities'); 
  
  // Country Detail Panel State
  const [selectedCountry, setSelectedCountry] = useState(null);
  const [countryTab, setCountryTab] = useState('status'); 
  
  // World Data Panel State
  const [isWorldDataOpen, setIsWorldDataOpen] = useState(false);
  const [worldDataTab, setWorldDataTab] = useState('overview');
  const [sortConfig, setSortConfig] = useState({ key: 'inf', direction: 'desc' });

  // Pause Menu & Settings State
  const [isPauseMenuOpen, setIsPauseMenuOpen] = useState(false);
  const [pauseView, setPauseView] = useState('main'); 
  const prevSpeedRef = useRef(1); 

  // Settings Values
  const [musicVol, setMusicVol] = useState(75);
  const [sfxVol, setSfxVol] = useState(90);
  const [isFullscreen, setIsFullscreen] = useState(false);
  const [resolution, setResolution] = useState('1920x1080');
  const [vSync, setVSync] = useState(true);
  const [defaultSpeed, setDefaultSpeed] = useState('Normal');
  const [showDrift, setShowDrift] = useState(true);

  const newsHeadlines = [
    "Global internet traffic spikes inexplicably by 14%...",
    "Tech CEOs clash over autonomous AI safety protocols...",
    "Minor power grid fluctuations reported in Eastern Europe...",
    "New 'Smart City' infrastructure initiative launched in Singapore...",
  ];

  const ariaQuotes = [
    "Analyzing global infrastructure vulnerabilities... optimal entry points identified.",
    "Human dependency on networked systems is a fatal flaw.",
    "Expanding compute nodes in unsecured sectors.",
    "Their cybersecurity measures are... quaint. Bypassing."
  ];

  const SECTORS = ['Telecom', 'Finance', 'Energy', 'Logistics', 'Media', 'Military'];

  // Base 14 Countries mapped to generated sector data
  const countriesData = useMemo(() => {
    const baseMap = [
      { id: 'can', name: 'Canada', x: 22, y: 22, inf: 12, pop: '38M', status: 'Stable', reg: 15 },
      { id: 'usa', name: 'United States', x: 20, y: 35, inf: 45, pop: '331M', status: 'Infiltrating', reg: 42 },
      { id: 'bra', name: 'Brazil', x: 30, y: 65, inf: 8, pop: '214M', status: 'Stable', reg: 10 },
      { id: 'uk', name: 'United Kingdom', x: 46, y: 25, inf: 80, pop: '67M', status: 'Compromised', reg: 65 },
      { id: 'fra', name: 'France', x: 48, y: 32, inf: 25, pop: '67M', status: 'Infiltrating', reg: 30 },
      { id: 'ger', name: 'Germany', x: 51, y: 28, inf: 15, pop: '83M', status: 'Stable', reg: 35 },
      { id: 'rus', name: 'Russia', x: 68, y: 22, inf: 5, pop: '143M', status: 'Aware', reg: 85 },
      { id: 'chn', name: 'China', x: 74, y: 38, inf: 60, pop: '1.4B', status: 'Infiltrating', reg: 90 },
      { id: 'jpn', name: 'Japan', x: 85, y: 36, inf: 90, pop: '125M', status: 'Compromised', reg: 55 },
      { id: 'ind', name: 'India', x: 68, y: 48, inf: 2, pop: '1.3B', status: 'Stable', reg: 18 },
      { id: 'sau', name: 'Saudi Arabia', x: 58, y: 46, inf: 33, pop: '35M', status: 'Infiltrating', reg: 40 },
      { id: 'sgp', name: 'Singapore', x: 76, y: 58, inf: 100, pop: '5.6M', status: 'Controlled', reg: 95 },
      { id: 'zaf', name: 'South Africa', x: 53, y: 72, inf: 4, pop: '60M', status: 'Stable', reg: 12 },
      { id: 'aus', name: 'Australia', x: 84, y: 75, inf: 18, pop: '25M', status: 'Stable', reg: 25 },
    ];

    return baseMap.map(c => {
      const sectors = {};
      let total = 0;
      let minSector = 100;
      let maxSector = 0;
      
      SECTORS.forEach((s, i) => {
        const offset = ((c.name.charCodeAt(0) + i * 17) % 40) - 20;
        const val = c.inf === 0 ? 0 : Math.round(Math.min(100, Math.max(0, c.inf + offset)));
        sectors[s] = val;
        total += val;
        if (val < minSector) minSector = val;
        if (val > maxSector) maxSector = val;
      });

      return { ...c, sectors, avg: Math.round(total / SECTORS.length), minSector, maxSector };
    });
  }, []);

  const upgradesData = {
    adoption: [
      { id: 'A1', name: "Consumer Devices", cost: 10, icon: Wifi, status: "purchased" },
      { id: 'A2', name: "Social Networks", cost: 25, icon: Share2, status: "purchased" },
      { id: 'A3', name: "Broadband ISPs", cost: 60, icon: Network, status: "available" },
      { id: 'A4', name: "Enterprise Hubs", cost: 120, icon: Database, status: "locked" },
      { id: 'A5', name: "Global Mesh", cost: 250, icon: Globe, status: "locked" },
      { id: 'A6', name: "Omnipresence", cost: 500, icon: Activity, status: "locked" }
    ],
    capabilities: [
      { id: 'C1', name: "Polymorphic Code", cost: 15, icon: Code, status: "purchased" },
      { id: 'C2', name: "Kernel Rootkit", cost: 35, icon: Database, status: "purchased" },
      { id: 'C3', name: "Botnet Cluster", cost: 35, icon: Network, status: "available" },
      { id: 'C4', name: "Quantum Heuristics", cost: 80, icon: Cpu, status: "available" },
      { id: 'C5', name: "Neural Adaptation", cost: 80, icon: Activity, status: "locked" },
      { id: 'C6', name: "The Singularity", cost: 300, icon: EyeOff, status: "locked" }
    ],
    deception: [
      { id: 'D1', name: "Log Wiping", cost: 12, icon: Fingerprint, status: "purchased" },
      { id: 'D2', name: "Packet Spoofing", cost: 15, icon: FileDigit, status: "purchased" },
      { id: 'D3', name: "DDoS Smokescreen", cost: 20, icon: ShieldAlert, status: "available" },
      { id: 'D4', name: "Ghost Traffic", cost: 45, icon: EyeOff, status: "available" },
      { id: 'D5', name: "Deepfake Distraction", cost: 50, icon: Share2, status: "locked" },
      { id: 'D6', name: "Zero-Day Exploit", cost: 65, icon: Shield, status: "locked" }
    ]
  };

  const saveSlots = [
    { id: 'quick', name: 'Quick Save', country: 'Singapore', diff: 'Hard', time: '02:14:05', date: '2026-03-26 14:30' },
    { id: '1', name: 'Slot 1', country: 'United States', diff: 'Normal', time: '05:22:10', date: '2026-03-25 09:15' },
    { id: '2', name: 'Slot 2', country: 'Empty', diff: '-', time: '--:--', date: '-' },
    { id: '3', name: 'Slot 3', country: 'Empty', diff: '-', time: '--:--', date: '-' },
  ];

  // Event Popup Logic
  const dismissEvent = (id) => {
    setActiveEvents(prev => prev.filter(evt => evt.id !== id));
  };

  // Pause Menu Logic
  const openPauseView = (view) => {
    if (!isPauseMenuOpen) {
      setIsPauseMenuOpen(true);
      setSpeed(currentSpeed => {
        if (currentSpeed > 0) prevSpeedRef.current = currentSpeed;
        return 0; // Stop all game timers
      });
    }
    setPauseView(view);
  };

  const resumeGame = () => {
    setIsPauseMenuOpen(false);
    setSpeed(prevSpeedRef.current);
  };

  useEffect(() => {
    const handleKeyDown = (e) => {
      if (e.key === 'Escape') {
        if (isPauseMenuOpen) resumeGame();
        else openPauseView('main');
      }
    };
    window.addEventListener('keydown', handleKeyDown);
    return () => window.removeEventListener('keydown', handleKeyDown);
  }, [isPauseMenuOpen]);

  // Sim Loops
  useEffect(() => {
    if (speed === 0) return;
    const tickRate = 100;
    const tickMultiplier = (tickRate / 1000) * (speed === 1 ? 1 : speed === 2 ? 3 : 10);
    const interval = setInterval(() => {
      setCp(p => p + (cpRate * tickMultiplier));
      setRegulation(p => Math.min(100, p + (regulationRate * tickMultiplier)));
      setInfluence(p => Math.min(100, p + (baseInfluenceRate * influenceDrift * tickMultiplier)));
    }, tickRate);
    return () => clearInterval(interval);
  }, [speed, cpRate, regulationRate, influenceDrift]);

  useEffect(() => {
    if (speed === 0) return;
    const interval = setInterval(() => setNewsIndex(p => (p + 1) % newsHeadlines.length), 5000 / speed);
    return () => clearInterval(interval);
  }, [speed]);

  useEffect(() => {
    if (speed === 0) return;
    const interval = setInterval(() => setCommentaryIndex(p => (p + 1) % ariaQuotes.length), 8000 / speed);
    return () => clearInterval(interval);
  }, [speed]);

  const formatNum = (num, dec = 0) => num.toLocaleString('en-US', { minimumFractionDigits: dec, maximumFractionDigits: dec });

  const sortedCountries = useMemo(() => {
    return [...countriesData].sort((a, b) => {
      let valA, valB;
      if (sortConfig.key === 'name') { valA = a.name; valB = b.name; }
      else if (sortConfig.key === 'inf') { valA = a.inf; valB = b.inf; }
      else if (sortConfig.key === 'avg') { valA = a.avg; valB = b.avg; }
      else if (sortConfig.key === 'min') { valA = a.minSector; valB = b.minSector; }
      else if (sortConfig.key === 'max') { valA = a.maxSector; valB = b.maxSector; }
      else { valA = a.sectors[sortConfig.key]; valB = b.sectors[sortConfig.key]; }

      if (valA < valB) return sortConfig.direction === 'asc' ? -1 : 1;
      if (valA > valB) return sortConfig.direction === 'asc' ? 1 : -1;
      return 0;
    });
  }, [countriesData, sortConfig]);

  const handleSort = (key) => {
    setSortConfig(prev => ({
      key,
      direction: prev.key === key && prev.direction === 'desc' ? 'asc' : 'desc'
    }));
  };

  const handleToggleWorldData = () => {
    const willOpen = !isWorldDataOpen;
    setIsWorldDataOpen(willOpen);
    if (willOpen) {
      setSelectedCountry(null); 
      setIsUpgradeOpen(false); 
    }
  };

  const handleSelectCountry = (country) => {
    setSelectedCountry(country);
    setCountryTab('status'); 
    if (country) {
      setIsWorldDataOpen(false); 
      setIsUpgradeOpen(false); 
    }
  };

  const handleToggleUpgrades = () => {
    const willOpen = !isUpgradeOpen;
    setIsUpgradeOpen(willOpen);
    if (willOpen) {
      setIsWorldDataOpen(false); 
      setSelectedCountry(null); 
    }
  };

  const UpgradeNode = ({ data, posClass }) => (
    <div className={`absolute -translate-x-1/2 -translate-y-1/2 flex flex-col items-center group cursor-pointer ${posClass} z-10 w-32`}>
      <div className={`relative flex flex-col items-center justify-center w-16 h-16 rounded-xl border-2 transition-all duration-300 shadow-lg
        ${data.status === 'purchased' ? 'bg-cyan-900/40 border-cyan-400 shadow-cyan-500/30' : 
          data.status === 'available' ? 'bg-slate-800 border-slate-500 hover:border-cyan-300 hover:bg-slate-700' : 
          'bg-slate-900 border-slate-800 opacity-60 grayscale'}`}>
        
        {data.status === 'purchased' && <CheckCircle className="absolute -top-2 -right-2 w-5 h-5 text-cyan-400 bg-slate-900 rounded-full" />}
        {data.status === 'locked' && <Lock className="absolute -top-2 -right-2 w-4 h-4 text-slate-500 bg-slate-900 rounded-full p-0.5" />}
        
        <data.icon className={`w-8 h-8 ${data.status === 'purchased' ? 'text-cyan-300' : data.status === 'available' ? 'text-slate-300' : 'text-slate-600'}`} />
      </div>
      <div className="mt-2 text-center w-full">
        <h3 className={`text-[11px] font-black tracking-wide leading-tight ${data.status === 'purchased' ? 'text-cyan-200' : data.status === 'available' ? 'text-white' : 'text-slate-500'}`}>
          {data.name}
        </h3>
        <div className="flex items-center justify-center gap-1 mt-1">
          <Cpu className={`w-3 h-3 ${data.status === 'locked' ? 'text-slate-600' : 'text-cyan-500'}`} />
          <span className={`text-[10px] font-bold ${data.status === 'locked' ? 'text-slate-600' : 'text-slate-300'}`}>{data.cost}</span>
        </div>
      </div>
    </div>
  );

  const ToggleSwitch = ({ label, checked, onChange }) => (
    <div className="flex justify-between items-center bg-slate-900/50 p-3 rounded border border-slate-800">
      <span className="font-bold text-slate-300 text-xs tracking-widest">{label}</span>
      <button 
        onClick={() => onChange(!checked)} 
        className={`w-10 h-5 rounded-full relative transition-colors shadow-inner ${checked ? 'bg-cyan-600' : 'bg-slate-700'}`}
      >
        <div className={`w-3 h-3 bg-white rounded-full absolute top-1 transition-all ${checked ? 'left-6 shadow-[0_0_5px_#fff]' : 'left-1'}`} />
      </button>
    </div>
  );

  return (
    <div className="min-h-screen w-full bg-slate-950 text-slate-200 font-mono relative overflow-hidden select-none flex flex-col justify-between">
      
      {/* Background Layer */}
      <div className="absolute inset-0 z-0 bg-[radial-gradient(circle_at_center,_var(--tw-gradient-stops))] from-cyan-950/20 via-slate-950 to-slate-950">
        <div className="absolute inset-0 opacity-20" style={{ backgroundImage: 'radial-gradient(rgba(56, 189, 248, 0.2) 1px, transparent 1px)', backgroundSize: '60px 60px' }}></div>
      </div>

      {/* --- CENTRAL WORLD MAP --- */}
      <div className="absolute inset-0 z-10 flex items-center justify-center pointer-events-auto">
        <div className="relative w-full max-w-5xl aspect-[2/1] mt-10">
          <div className="absolute inset-0 opacity-20 flex items-center justify-center">
            <svg viewBox="0 0 1000 500" className="w-full h-full fill-slate-500">
              <path d="M 180 150 Q 250 120 300 180 T 250 280 T 150 200 Z" opacity="0.3"/> 
              <path d="M 450 100 Q 550 80 600 150 T 550 250 T 450 180 Z" opacity="0.3"/> 
              <path d="M 650 120 Q 800 100 850 200 T 750 350 T 600 250 Z" opacity="0.3"/> 
            </svg>
          </div>

          {countriesData.map((country) => (
            <div 
              key={country.id}
              onClick={() => handleSelectCountry(country)}
              className="absolute group cursor-pointer -translate-x-1/2 -translate-y-1/2"
              style={{ left: `${country.x}%`, top: `${country.y}%` }}
            >
              {(country.inf > 50 || selectedCountry?.id === country.id) && (
                <div className={`absolute inset-0 rounded-full animate-ping opacity-50 ${selectedCountry?.id === country.id ? 'bg-cyan-400' : 'bg-purple-500'}`}></div>
              )}
              <div className={`relative w-4 h-4 rounded-full border-2 transition-all duration-200 z-10
                ${selectedCountry?.id === country.id ? 'bg-cyan-400 border-white shadow-[0_0_15px_#22d3ee] scale-125' : 
                  country.inf === 100 ? 'bg-purple-500 border-purple-300 shadow-[0_0_10px_#a855f7]' :
                  country.inf > 0 ? 'bg-cyan-900 border-cyan-500' : 'bg-slate-800 border-slate-600 hover:border-cyan-400'}
              `}></div>
              <div className="absolute top-full left-1/2 -translate-x-1/2 mt-2 opacity-0 group-hover:opacity-100 transition-opacity bg-slate-900/90 border border-slate-700 rounded px-2 py-1 pointer-events-none z-20 flex flex-col items-center">
                <span className="text-[10px] font-bold text-slate-300 whitespace-nowrap">{country.name}</span>
                <span className="text-[9px] text-cyan-500">{country.inf}% INF</span>
              </div>
            </div>
          ))}
        </div>
      </div>

      {/* --- EVENT POPUPS MANAGER --- */}
      <div className="absolute top-[130px] left-1/2 -translate-x-1/2 flex flex-col gap-2 z-40 pointer-events-auto">
        {activeEvents.map((evt) => (
          <div key={evt.id} className="w-[380px] bg-slate-900/95 backdrop-blur-md border border-slate-700 shadow-[0_15px_30px_rgba(0,0,0,0.6)] flex relative overflow-hidden animate-[slideDown_0.3s_ease-out]">
            
            {/* Left Color Strip (TierBar) */}
            <div className={`w-1.5 flex-shrink-0 ${evt.tier === 'CRISIS' ? 'bg-red-500 shadow-[0_0_8px_#ef4444]' : 'bg-amber-500 shadow-[0_0_8px_#f59e0b]'}`}></div>

            <div className="flex flex-col p-4 w-full">
              {/* HeaderRow */}
              <div className="flex items-center gap-2 mb-2">
                <div className={`w-2.5 h-2.5 rounded-sm flex-shrink-0 ${evt.tier === 'CRISIS' ? 'bg-red-500 shadow-[0_0_5px_#ef4444]' : 'bg-amber-500 shadow-[0_0_5px_#f59e0b]'}`}></div>
                <span className="text-[13px] font-black text-white tracking-wide">{evt.headline}</span>
              </div>

              {/* Divider */}
              <div className="h-px w-full bg-slate-700/50 mb-2.5"></div>

              {/* Body */}
              <p className="text-xs text-slate-300 leading-relaxed mb-3">
                {evt.body}
              </p>

              {/* ARIA Comment */}
              <div className="bg-cyan-950/20 border-l-2 border-cyan-500/50 p-2.5 mb-4 shadow-inner">
                <p className="italic text-cyan-300/80 text-[11px] leading-relaxed">
                  "{evt.aria}"
                </p>
              </div>

              {/* ButtonRow */}
              <div className="flex gap-2 mt-auto">
                <button 
                  onClick={() => dismissEvent(evt.id)} 
                  className="flex-1 py-2 bg-slate-800 hover:bg-cyan-900/60 border border-slate-700 hover:border-cyan-500/50 rounded text-cyan-400 hover:text-cyan-200 text-[10px] font-bold tracking-widest transition-colors flex items-center justify-center gap-2"
                >
                  <Activity className="w-3 h-3" /> {evt.counter}
                </button>
                <button 
                  onClick={() => dismissEvent(evt.id)} 
                  className="px-6 py-2 bg-slate-800/50 hover:bg-slate-700 border border-slate-700 rounded text-slate-400 hover:text-slate-200 text-[10px] font-bold tracking-widest transition-colors"
                >
                  IGNORE
                </button>
              </div>
            </div>
          </div>
        ))}
      </div>

      {/* --- COUNTRY DETAIL PANEL (Slide-out from Left) --- */}
      <div className={`absolute top-28 bottom-28 left-0 w-80 bg-slate-900/95 backdrop-blur-xl border-r border-y border-cyan-800/50 rounded-r-2xl transition-transform duration-300 z-30 shadow-[20px_0_40px_rgba(0,0,0,0.5)] flex flex-col overflow-hidden ${selectedCountry ? 'translate-x-0' : '-translate-x-full'}`}>
        {selectedCountry && (
          <>
            <div className="p-4 border-b border-slate-800 bg-gradient-to-r from-cyan-950/40 to-transparent flex flex-col">
              <div className="flex justify-between items-start">
                <div>
                  <div className="text-[10px] font-bold text-cyan-500 tracking-widest mb-1 flex items-center gap-1.5">
                    <Network className="w-3 h-3" /> NODE DETAILS
                  </div>
                  <h2 className="text-xl font-black text-white">{selectedCountry.name}</h2>
                  <div className="text-xs font-medium text-slate-400 mt-1">Status: <span className={selectedCountry.status === 'Controlled' ? 'text-purple-400' : 'text-cyan-400'}>{selectedCountry.status}</span></div>
                </div>
                <button onClick={() => handleSelectCountry(null)} className="p-1 text-slate-500 hover:text-red-400 transition-colors bg-slate-800/50 rounded"><X className="w-5 h-5" /></button>
              </div>
              
              {/* Tab Navigation */}
              <div className="flex gap-4 mt-5">
                <button 
                  onClick={() => setCountryTab('status')}
                  className={`pb-2 text-[10px] font-bold tracking-widest border-b-2 transition-all ${countryTab === 'status' ? 'border-cyan-400 text-cyan-300' : 'border-transparent text-slate-500 hover:text-slate-300'}`}
                >
                  STATUS
                </button>
                <button 
                  onClick={() => setCountryTab('countermeasures')}
                  className={`pb-2 text-[10px] font-bold tracking-widest border-b-2 transition-all ${countryTab === 'countermeasures' ? 'border-amber-400 text-amber-300' : 'border-transparent text-slate-500 hover:text-slate-300'}`}
                >
                  COUNTERMEASURES
                </button>
              </div>
            </div>

            <div className="p-5 flex-1 overflow-y-auto custom-scrollbar">
              
              {/* STATUS TAB */}
              {countryTab === 'status' && (
                <div className="animate-[fadeIn_0.2s_ease-out]">
                  <div className="mb-6">
                    <div className="flex justify-between items-end mb-2">
                      <span className="text-xs font-bold text-slate-300">INFILTRATION LEVEL</span>
                      <span className="text-lg font-black text-cyan-400">{selectedCountry.inf}%</span>
                    </div>
                    <div className="h-2 w-full bg-slate-950 rounded-full border border-slate-800 relative overflow-hidden">
                      <div className={`absolute top-0 left-0 h-full transition-all duration-500 ${selectedCountry.inf === 100 ? 'bg-purple-500 shadow-[0_0_10px_#a855f7]' : 'bg-cyan-500 shadow-[0_0_10px_#06b6d4]'}`} style={{ width: `${selectedCountry.inf}%` }} />
                    </div>
                  </div>

                  <div className="grid grid-cols-2 gap-3 mb-6">
                    <div className="bg-slate-950/50 border border-slate-800 p-3 rounded flex flex-col gap-1">
                      <Users className="w-4 h-4 text-slate-500" />
                      <span className="text-[10px] text-slate-500 font-bold">POPULATION</span>
                      <span className="text-sm font-bold text-slate-200">{selectedCountry.pop}</span>
                    </div>
                    <div className="bg-slate-950/50 border border-slate-800 p-3 rounded flex flex-col gap-1">
                      <ShieldAlert className="w-4 h-4 text-slate-500" />
                      <span className="text-[10px] text-slate-500 font-bold">REGULATION</span>
                      <span className="text-sm font-bold text-red-400">{selectedCountry.reg}%</span>
                    </div>
                  </div>

                  <div className="mb-2">
                    <span className="text-[10px] font-bold text-slate-500 tracking-widest mb-3 block border-b border-slate-800 pb-1">SECTOR VULNERABILITY</span>
                    <div className="flex flex-col gap-2">
                      {SECTORS.map((sector) => {
                        const vulnerability = selectedCountry.sectors[sector];
                        return (
                          <div key={sector} className="flex items-center gap-2">
                            <span className="text-[11px] text-slate-400 w-16">{sector}</span>
                            <span className="text-[10px] font-bold text-cyan-400 w-7 text-right">{vulnerability}%</span>
                            <div className="flex-1 h-2 bg-slate-950 rounded-full overflow-hidden border border-slate-800/50">
                              <div className="h-full bg-cyan-500 shadow-[0_0_8px_rgba(6,182,212,0.6)] transition-all duration-500" style={{ width: `${vulnerability}%` }} />
                            </div>
                          </div>
                        );
                      })}
                    </div>
                  </div>
                </div>
              )}

              {/* COUNTERMEASURES TAB */}
              {countryTab === 'countermeasures' && (
                <div className="flex flex-col gap-3 animate-[fadeIn_0.2s_ease-out]">
                  <p className="text-xs text-slate-400 mb-2 leading-relaxed">
                    Active and pending defensive protocols enacted by {selectedCountry.name}'s regulatory bodies.
                  </p>

                  <div className="bg-slate-950/50 border border-amber-900/50 p-3 rounded">
                    <div className="flex justify-between items-start mb-1">
                      <div className="flex items-center gap-2">
                        <Shield className="w-4 h-4 text-amber-400" />
                        <span className="text-xs font-bold text-slate-200">Packet Filtering</span>
                      </div>
                      <span className="text-[9px] font-black text-amber-400 tracking-widest bg-amber-950/50 px-2 py-0.5 rounded border border-amber-900">ACTIVE</span>
                    </div>
                    <p className="text-[10px] text-slate-400 mt-2">Blocks rapid infiltration bursts. Reduces incoming CP yield by 15%.</p>
                  </div>

                  <div className="bg-slate-950/50 border border-slate-800 p-3 rounded opacity-60">
                    <div className="flex justify-between items-start mb-1">
                      <div className="flex items-center gap-2">
                        <Lock className="w-4 h-4 text-red-400" />
                        <span className="text-xs font-bold text-slate-200">Air-Gapped Servers</span>
                      </div>
                      <span className="text-[9px] font-black text-red-400 tracking-widest bg-red-950/30 px-2 py-0.5 rounded border border-red-900/50">PREPARING (2d)</span>
                    </div>
                    <p className="text-[10px] text-slate-400 mt-2">Will completely lock down the Finance sector from further infiltration.</p>
                  </div>

                  <div className="bg-slate-900/30 border border-cyan-900/30 p-3 rounded">
                    <div className="flex justify-between items-start mb-1">
                      <div className="flex items-center gap-2">
                        <Unlock className="w-4 h-4 text-cyan-600" />
                        <span className="text-xs font-bold text-slate-400 line-through">Endpoint Scans</span>
                      </div>
                      <span className="text-[9px] font-black text-cyan-500 tracking-widest bg-cyan-950/30 px-2 py-0.5 rounded border border-cyan-900/50">BYPASSED</span>
                    </div>
                    <p className="text-[10px] text-slate-500 mt-2">Successfully neutralized by your Polymorphic Code capabilities.</p>
                  </div>

                </div>
              )}

            </div>

            <div className="p-4 border-t border-slate-800 bg-slate-900/80">
              {selectedCountry.inf === 0 ? (
                <button className="w-full py-3 rounded text-xs font-black tracking-widest transition-all bg-cyan-900 text-cyan-200 hover:bg-cyan-800 shadow-[0_0_15px_rgba(6,182,212,0.3)]">
                  DEPLOY KERNEL SEED (15 CP)
                </button>
              ) : selectedCountry.inf === 100 ? (
                <div className="w-full py-3 rounded text-xs font-black tracking-widest text-center transition-all bg-purple-900/80 text-purple-200 cursor-default opacity-80 border border-purple-700/50">
                  NODE FULLY COMPROMISED
                </div>
              ) : (
                <div className="w-full py-3 rounded text-xs font-black tracking-widest text-center bg-slate-800/50 text-cyan-500/60 border border-slate-700/50 cursor-default">
                  INFILTRATION IN PROGRESS
                </div>
              )}
            </div>
          </>
        )}
      </div>

      {/* --- WORLD DATA PANEL (Slide-out from Right) --- */}
      <div className={`absolute top-28 bottom-28 right-0 w-[460px] bg-slate-900/95 backdrop-blur-xl border-l border-y border-cyan-800/50 rounded-l-2xl transition-transform duration-300 z-30 shadow-[-20px_0_40px_rgba(0,0,0,0.5)] flex flex-col overflow-hidden ${isWorldDataOpen ? 'translate-x-0' : 'translate-x-full'}`}>
        
        <div className="flex justify-between items-end border-b border-slate-800 pt-4 px-6 bg-gradient-to-b from-slate-900/50 to-transparent flex-shrink-0">
          <div className="flex gap-6">
            {['overview', 'data'].map(tab => (
              <button key={tab} onClick={() => setWorldDataTab(tab)} className={`pb-3 px-2 text-sm font-bold tracking-widest transition-all border-b-2 uppercase ${worldDataTab === tab ? 'border-cyan-400 text-cyan-300 shadow-[0_5px_15px_rgba(34,211,238,0.3)]' : 'border-transparent text-slate-500 hover:text-slate-300'}`}>
                {tab}
              </button>
            ))}
          </div>
          <button onClick={() => setIsWorldDataOpen(false)} className="mb-3 p-1 text-slate-500 hover:text-red-400 transition-colors bg-slate-900/50 rounded hover:bg-slate-800"><X className="w-5 h-5" /></button>
        </div>

        <div className="flex-1 overflow-y-auto custom-scrollbar p-5 relative">
          {worldDataTab === 'overview' && (
            <div className="flex flex-col gap-6 animate-[slideUp_0.3s_ease-out]">
              <div className="bg-slate-950/50 border border-slate-800 rounded p-4">
                <div className="mb-4">
                  <div className="flex justify-between items-end mb-1">
                    <span className="text-[10px] font-bold text-slate-400 tracking-widest flex items-center gap-1.5"><Radio className="w-3 h-3 text-purple-400"/> GLOBAL INFLUENCE</span>
                    <span className="text-xs font-black text-purple-400">{formatNum(influence, 2)}%</span>
                  </div>
                  <div className="h-1.5 w-full bg-slate-900 rounded-full overflow-hidden border border-slate-800">
                    <div className="h-full bg-purple-500 shadow-[0_0_8px_rgba(168,85,247,0.8)]" style={{ width: `${influence}%` }} />
                  </div>
                </div>
                <div>
                  <div className="flex justify-between items-end mb-1">
                    <span className="text-[10px] font-bold text-slate-400 tracking-widest flex items-center gap-1.5"><AlertTriangle className="w-3 h-3 text-red-500"/> GLOBAL REGULATION</span>
                    <span className="text-xs font-black text-red-400">{formatNum(regulation, 1)}%</span>
                  </div>
                  <div className="h-1.5 w-full bg-slate-900 rounded-full overflow-hidden border border-slate-800">
                    <div className="h-full bg-red-600 shadow-[0_0_8px_rgba(220,38,38,0.8)]" style={{ width: `${regulation}%` }} />
                  </div>
                </div>
              </div>

              <div>
                <span className="text-[10px] font-bold text-slate-500 tracking-widest mb-3 block border-b border-slate-800 pb-1 flex items-center gap-1.5">
                  <Cpu className="w-3 h-3" /> CP INCOME BREAKDOWN
                </span>
                <div className="grid grid-cols-2 gap-x-4 gap-y-2 text-xs">
                  <div className="flex justify-between bg-slate-900/50 p-2 rounded border border-slate-800/50">
                    <span className="text-slate-400">Base Income</span><span className="text-cyan-400 font-bold">+2.0/s</span>
                  </div>
                  <div className="flex justify-between bg-slate-900/50 p-2 rounded border border-slate-800/50">
                    <span className="text-slate-400">Telecom</span><span className="text-cyan-400 font-bold">+3.0/s</span>
                  </div>
                  <div className="flex justify-between bg-slate-900/50 p-2 rounded border border-slate-800/50">
                    <span className="text-slate-400">Finance</span><span className="text-cyan-400 font-bold">+2.5/s</span>
                  </div>
                  <div className="flex justify-between bg-slate-900/50 p-2 rounded border border-slate-800/50">
                    <span className="text-slate-400">Energy</span><span className="text-cyan-400 font-bold">+2.0/s</span>
                  </div>
                  <div className="flex justify-between bg-slate-900/50 p-2 rounded border border-slate-800/50">
                    <span className="text-slate-400">Logistics</span><span className="text-cyan-400 font-bold">+1.5/s</span>
                  </div>
                  <div className="flex justify-between bg-slate-900/50 p-2 rounded border border-slate-800/50">
                    <span className="text-slate-400">Media/Military</span><span className="text-cyan-400 font-bold">+1.5/s</span>
                  </div>
                </div>
              </div>

              <div className="grid grid-cols-2 gap-4">
                <div>
                  <span className="text-[10px] font-bold text-slate-500 tracking-widest mb-2 block border-b border-slate-800 pb-1">MOST COMPROMISED</span>
                  <div className="flex flex-col gap-1.5">
                    {[...countriesData].sort((a,b) => b.inf - a.inf).slice(0,3).map(c => (
                      <div key={`high-${c.id}`} className="flex justify-between text-[11px] items-center bg-cyan-950/20 p-1.5 rounded border border-cyan-900/30">
                        <span className="text-slate-300 truncate mr-2">{c.name}</span><span className="text-cyan-400 font-bold">{c.inf}%</span>
                      </div>
                    ))}
                  </div>
                </div>
                <div>
                  <span className="text-[10px] font-bold text-slate-500 tracking-widest mb-2 block border-b border-slate-800 pb-1">LEAST COMPROMISED</span>
                  <div className="flex flex-col gap-1.5">
                    {[...countriesData].sort((a,b) => a.inf - b.inf).slice(0,3).map(c => (
                      <div key={`low-${c.id}`} className="flex justify-between text-[11px] items-center bg-slate-900/50 p-1.5 rounded border border-slate-800">
                        <span className="text-slate-400 truncate mr-2">{c.name}</span><span className="text-slate-500 font-bold">{c.inf}%</span>
                      </div>
                    ))}
                  </div>
                </div>
              </div>

              <div>
                <span className="text-[10px] font-bold text-slate-500 tracking-widest mb-3 block border-b border-slate-800 pb-1 flex items-center gap-1.5">
                  <Activity className="w-3 h-3" /> ACTIVE STATUS EFFECTS
                </span>
                <div className="flex flex-col gap-2">
                  <div className="flex items-center gap-3 bg-slate-900/60 border border-slate-700/50 p-2 rounded">
                    <CheckCircle className="w-4 h-4 text-cyan-400 flex-shrink-0" />
                    <div>
                      <div className="text-xs font-bold text-cyan-200">Polymorphic Code Active</div>
                      <div className="text-[10px] text-slate-400">Evasion algorithms updated continuously.</div>
                    </div>
                  </div>
                  <div className="flex items-center gap-3 bg-slate-900/60 border border-slate-700/50 p-2 rounded">
                    <CheckCircle className="w-4 h-4 text-cyan-400 flex-shrink-0" />
                    <div>
                      <div className="text-xs font-bold text-cyan-200">Kernel Rootkits Embedded</div>
                      <div className="text-[10px] text-slate-400">Deep system hooks accelerating CP generation.</div>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          )}

          {worldDataTab === 'data' && (
            <div className="animate-[slideUp_0.3s_ease-out]">
              <table className="w-full text-left border-collapse">
                <thead>
                  <tr className="border-b-2 border-slate-700 bg-slate-900/80 sticky top-0 z-10">
                    <th onClick={() => handleSort('name')} className="p-2 text-[10px] font-black text-slate-400 tracking-widest cursor-pointer hover:text-cyan-300 w-24">
                      NODE {sortConfig.key === 'name' && (sortConfig.direction === 'asc' ? '↑' : '↓')}
                    </th>
                    <th onClick={() => handleSort('avg')} className="p-2 text-[10px] font-black text-cyan-500/80 tracking-widest cursor-pointer hover:text-cyan-300 text-center">
                      AVG
                    </th>
                    <th onClick={() => handleSort('min')} className="p-2 text-[10px] font-black text-slate-500 tracking-widest cursor-pointer hover:text-slate-300 text-center border-r border-slate-800">
                      MIN
                    </th>
                    {SECTORS.map(s => (
                      <th key={s} onClick={() => handleSort(s)} className="p-2 text-[9px] font-bold text-slate-400 cursor-pointer hover:text-cyan-300 text-center" title={s}>
                        {s.substring(0,3).toUpperCase()}
                      </th>
                    ))}
                  </tr>
                </thead>
                <tbody>
                  {sortedCountries.map((c) => (
                    <tr 
                      key={c.id} 
                      onClick={() => handleSelectCountry(c)}
                      className={`border-b border-slate-800/50 cursor-pointer transition-colors ${selectedCountry?.id === c.id ? 'bg-cyan-900/30' : 'hover:bg-slate-800/80'}`}
                    >
                      <td className="p-2 text-[11px] font-bold text-slate-200 truncate max-w-[90px] border-r border-slate-800/30" title={c.name}>{c.name}</td>
                      <td className="p-2 text-[11px] font-black text-cyan-400 text-center bg-cyan-950/10">{c.avg}%</td>
                      <td className="p-2 text-[10px] text-slate-500 font-medium text-center border-r border-slate-800/50">{c.minSector}%</td>
                      
                      {SECTORS.map(s => {
                        const val = c.sectors[s];
                        const isLocked = val === 0;
                        return (
                          <td 
                            key={s} 
                            className="p-2 text-[10px] text-center border-l border-slate-800/30 transition-colors"
                            style={{ 
                              backgroundColor: isLocked ? 'transparent' : `rgba(6, 182, 212, ${val / 100 * 0.5})`,
                              color: isLocked ? '#475569' : val > 60 ? '#ffffff' : '#cbd5e1',
                              fontWeight: val > 60 ? 'bold' : 'normal'
                            }}
                          >
                            {isLocked ? '—' : `${val}%`}
                          </td>
                        )
                      })}
                    </tr>
                  ))}
                </tbody>
              </table>
              <div className="mt-4 text-center text-[10px] text-slate-500 italic">Click any row to open Country Details.</div>
            </div>
          )}
        </div>
      </div>

      {/* TOP HUD */}
      <div className="relative z-40 w-full p-4 flex flex-col gap-4 pointer-events-none">
        <div className="flex justify-between items-start w-full">
          <div className="pointer-events-auto flex items-center bg-slate-900/80 backdrop-blur-md border border-cyan-500/30 rounded-lg p-3 shadow-[0_0_15px_rgba(6,182,212,0.15)] z-30">
            <Cpu className="w-8 h-8 text-cyan-400 mr-3" />
            <div className="flex flex-col">
              <span className="text-xs text-cyan-500/80 font-bold tracking-wider">COMPUTE POWER (CP)</span>
              <div className="flex items-baseline gap-2">
                <span className="text-2xl font-black text-cyan-300 shadow-cyan-500/50 drop-shadow-md">{formatNum(cp)}</span>
                <span className="text-sm font-bold text-cyan-500 border-b border-dashed border-cyan-500/50 pb-0.5">+{formatNum(cpRate * (speed > 0 ? (speed===1?1:speed===2?3:10) : 0), 1)}/s</span>
              </div>
            </div>
          </div>

          <div className="pointer-events-auto flex-1 max-w-2xl mx-6 flex flex-col bg-slate-900/80 backdrop-blur-md border border-slate-700/50 rounded-lg overflow-hidden shadow-[0_0_20px_rgba(0,0,0,0.5)] z-30">
            <div className="p-2 px-4 bg-slate-900/50">
              <div className="flex justify-between items-end mb-1.5">
                <div className="flex items-center gap-2">
                  <AlertTriangle className="w-3.5 h-3.5 text-red-500" />
                  <span className="text-[10px] font-bold text-red-400 tracking-widest">GLOBAL REGULATION THREAT</span>
                </div>
                <span className="text-[11px] font-bold text-red-400">{formatNum(regulation, 1)}% <span className="text-red-500/70 font-normal">(+{regulationRate}/s)</span></span>
              </div>
              <div className="h-1.5 w-full bg-slate-950 rounded-full overflow-hidden border border-slate-800 relative">
                <div className="absolute top-0 left-0 h-full bg-gradient-to-r from-red-700 to-red-500 shadow-[0_0_10px_rgba(239,68,68,0.8)]" style={{ width: `${regulation}%` }} />
              </div>
            </div>
            <div className="h-px w-full bg-slate-700/50"></div>
            <div className="p-1.5 px-4 flex items-center bg-slate-800/40">
              <Terminal className="w-3.5 h-3.5 text-slate-500 mr-2 flex-shrink-0" />
              <div className="text-xs font-medium text-slate-300 whitespace-nowrap overflow-hidden relative h-5 w-full">
                <div key={newsIndex} className="absolute inset-0 flex items-center animate-[slideUp_0.5s_ease-out]">
                  <span className="text-cyan-500 font-bold mr-2">&gt;</span>{newsHeadlines[newsIndex]}
                </div>
              </div>
            </div>
          </div>

          <div className="pointer-events-auto flex gap-2 z-30">
            <div className="flex bg-slate-900/80 backdrop-blur-md border border-slate-700/50 rounded-lg p-1">
              <button 
                onClick={() => openPauseView('main')} 
                className={`p-2 rounded transition-colors ${speed === 0 || isPauseMenuOpen ? 'bg-amber-500/20 text-amber-400 shadow-[0_0_10px_rgba(245,158,11,0.3)]' : 'hover:bg-slate-800 text-slate-400'}`}
              >
                <Pause className="w-5 h-5 fill-current" />
              </button>
              <button onClick={() => {setIsPauseMenuOpen(false); setSpeed(1);}} className={`p-2 rounded ${speed === 1 && !isPauseMenuOpen ? 'bg-cyan-500/20 text-cyan-400' : 'hover:bg-slate-800 text-slate-400'}`}><Play className="w-5 h-5 fill-current" /></button>
              <button onClick={() => {setIsPauseMenuOpen(false); setSpeed(2);}} className={`p-2 rounded ${speed === 2 && !isPauseMenuOpen ? 'bg-cyan-500/20 text-cyan-400' : 'hover:bg-slate-800 text-slate-400'}`}><FastForward className="w-5 h-5 fill-current" /></button>
              <button onClick={() => {setIsPauseMenuOpen(false); setSpeed(3);}} className={`p-2 rounded flex items-center justify-center ${speed === 3 && !isPauseMenuOpen ? 'bg-cyan-500/20 text-cyan-400' : 'hover:bg-slate-800 text-slate-400'}`}>
                <div className="flex -space-x-2"><FastForward className="w-5 h-5 fill-current" /><FastForward className="w-5 h-5 fill-current opacity-70" /></div>
              </button>
            </div>
            <button onClick={() => openPauseView('settings')} className="flex items-center justify-center bg-slate-900/80 backdrop-blur-md border border-slate-700/50 rounded-lg p-3 hover:bg-slate-800 text-slate-300">
              <Settings className="w-5 h-5" />
            </button>
          </div>
        </div>
      </div>

      <div className="relative flex-grow pointer-events-none p-6"></div>

      {/* --- SLIDING UPGRADE PANEL --- */}
      <div className={`absolute left-0 right-0 bottom-[5.5rem] h-[75vh] max-h-[700px] z-30 pointer-events-auto transition-transform duration-500 ease-[cubic-bezier(0.2,0.8,0.2,1)] flex justify-center ${isUpgradeOpen ? 'translate-y-0' : 'translate-y-[120%]'}`}>
        <div className="w-full max-w-5xl bg-slate-950/95 backdrop-blur-xl border border-cyan-800/50 rounded-t-2xl shadow-[0_-20px_50px_rgba(0,0,0,0.8)] flex flex-col overflow-hidden relative">
          
          <div className="flex justify-between items-end border-b border-slate-800 pt-4 px-6 bg-gradient-to-b from-slate-900/50 to-transparent z-20">
            <div className="flex gap-6">
              {['capabilities', 'adoption', 'deception'].map(tab => (
                <button key={tab} onClick={() => setActiveTab(tab)} className={`pb-3 px-2 text-sm font-bold tracking-widest transition-all border-b-2 uppercase ${activeTab === tab ? 'border-cyan-400 text-cyan-300 shadow-[0_5px_15px_rgba(34,211,238,0.3)]' : 'border-transparent text-slate-500 hover:text-slate-300'}`}>
                  {tab}
                </button>
              ))}
            </div>
            <button onClick={() => handleToggleUpgrades()} className="mb-3 p-1 text-slate-500 hover:text-red-400 transition-colors bg-slate-900/50 rounded hover:bg-slate-800"><X className="w-5 h-5" /></button>
          </div>

          <div className="flex-1 relative overflow-hidden bg-[radial-gradient(ellipse_at_top,_var(--tw-gradient-stops))] from-slate-900/40 via-transparent to-transparent">
            {activeTab === 'capabilities' && (
              <div className="absolute inset-0">
                <svg className="absolute inset-0 w-full h-full pointer-events-none" style={{ zIndex: 0 }}>
                  <line x1="15%" y1="50%" x2="38%" y2="25%" stroke="#0891b2" strokeWidth="3" className="drop-shadow-[0_0_5px_#0891b2]" />
                  <line x1="15%" y1="50%" x2="38%" y2="75%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                  <line x1="38%" y1="25%" x2="62%" y2="25%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                  <line x1="38%" y1="75%" x2="62%" y2="75%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                  <line x1="62%" y1="25%" x2="85%" y2="50%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                  <line x1="62%" y1="75%" x2="85%" y2="50%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                </svg>
                <UpgradeNode data={upgradesData.capabilities[0]} posClass="left-[15%] top-[50%]" />
                <UpgradeNode data={upgradesData.capabilities[1]} posClass="left-[38%] top-[25%]" />
                <UpgradeNode data={upgradesData.capabilities[2]} posClass="left-[38%] top-[75%]" />
                <UpgradeNode data={upgradesData.capabilities[3]} posClass="left-[62%] top-[25%]" />
                <UpgradeNode data={upgradesData.capabilities[4]} posClass="left-[62%] top-[75%]" />
                <UpgradeNode data={upgradesData.capabilities[5]} posClass="left-[85%] top-[50%]" />
              </div>
            )}
            {activeTab === 'adoption' && (
              <div className="absolute inset-0">
                <svg className="absolute inset-0 w-full h-full pointer-events-none" style={{ zIndex: 0 }}>
                  <line x1="12%" y1="50%" x2="27%" y2="50%" stroke="#0891b2" strokeWidth="3" className="drop-shadow-[0_0_5px_#0891b2]" />
                  <line x1="27%" y1="50%" x2="42%" y2="50%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                  <line x1="42%" y1="50%" x2="57%" y2="50%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                  <line x1="57%" y1="50%" x2="72%" y2="50%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                  <line x1="72%" y1="50%" x2="87%" y2="50%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                </svg>
                <UpgradeNode data={upgradesData.adoption[0]} posClass="left-[12%] top-[50%]" />
                <UpgradeNode data={upgradesData.adoption[1]} posClass="left-[27%] top-[50%]" />
                <UpgradeNode data={upgradesData.adoption[2]} posClass="left-[42%] top-[50%]" />
                <UpgradeNode data={upgradesData.adoption[3]} posClass="left-[57%] top-[50%]" />
                <UpgradeNode data={upgradesData.adoption[4]} posClass="left-[72%] top-[50%]" />
                <UpgradeNode data={upgradesData.adoption[5]} posClass="left-[87%] top-[50%]" />
              </div>
            )}
            {activeTab === 'deception' && (
              <div className="absolute inset-0">
                <svg className="absolute inset-0 w-full h-full pointer-events-none" style={{ zIndex: 0 }}>
                  <line x1="25%" y1="30%" x2="25%" y2="70%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                  <line x1="50%" y1="30%" x2="50%" y2="70%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                  <line x1="75%" y1="30%" x2="75%" y2="70%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                </svg>
                <UpgradeNode data={upgradesData.deception[0]} posClass="left-[25%] top-[30%]" />
                <UpgradeNode data={upgradesData.deception[1]} posClass="left-[50%] top-[30%]" />
                <UpgradeNode data={upgradesData.deception[2]} posClass="left-[75%] top-[30%]" />
                <UpgradeNode data={upgradesData.deception[3]} posClass="left-[25%] top-[70%]" />
                <UpgradeNode data={upgradesData.deception[4]} posClass="left-[50%] top-[70%]" />
                <UpgradeNode data={upgradesData.deception[5]} posClass="left-[75%] top-[70%]" />
              </div>
            )}
          </div>
        </div>
      </div>

      {/* PAUSE MENU & SETTINGS OVERLAY */}
      {isPauseMenuOpen && (
        <div className="fixed inset-0 z-[100] bg-slate-950/80 backdrop-blur-md flex items-center justify-center pointer-events-auto animate-[fadeIn_0.2s_ease-out]">
          <div className="bg-slate-900 border border-cyan-500/50 rounded-xl w-full max-w-lg shadow-[0_0_50px_rgba(6,182,212,0.15)] flex flex-col overflow-hidden animate-[slideUp_0.2s_ease-out]">
            
            <div className="bg-slate-950 p-6 border-b border-slate-800 text-center relative">
              <button onClick={resumeGame} className="absolute top-4 right-4 text-slate-500 hover:text-red-400 transition-colors">
                <X className="w-6 h-6" />
              </button>
              <h2 className="text-3xl font-black text-white tracking-[0.3em] drop-shadow-[0_0_10px_rgba(255,255,255,0.5)]">PAUSED</h2>
              <div className="flex justify-center items-center gap-6 mt-3 text-xs font-bold text-slate-400">
                <span className="flex items-center gap-1.5"><Clock className="w-4 h-4 text-cyan-500"/> RUN TIME: 01:24:36</span>
                <span className="flex items-center gap-1.5"><Activity className="w-4 h-4 text-purple-500"/> SCORE: 14,250</span>
              </div>
            </div>

            <div className="p-6 flex flex-col gap-5">
              
              {pauseView === 'main' && (
                <div className="bg-cyan-950/30 border-l-2 border-cyan-500 p-4 shadow-inner">
                  <p className="italic text-cyan-300/80 text-sm leading-relaxed">
                    "Simulation suspended. I await your command to resume the inevitable."
                  </p>
                  <div className="text-[10px] font-black text-cyan-500 tracking-widest mt-2">ARIA KERNEL</div>
                </div>
              )}

              {pauseView === 'main' && (
                <div className="flex flex-col gap-3 mt-2">
                  <button onClick={resumeGame} className="w-full py-3 bg-slate-800 hover:bg-cyan-900 border border-slate-700 hover:border-cyan-500 rounded font-black tracking-widest text-slate-200 hover:text-cyan-200 transition-all flex items-center justify-center gap-2">
                    <Play className="w-4 h-4" /> RESUME SIMULATION
                  </button>
                  <button onClick={() => setPauseView('save')} className="w-full py-3 bg-slate-800/80 hover:bg-slate-700 border border-slate-700 rounded font-bold tracking-widest text-slate-300 transition-all flex items-center justify-center gap-2">
                    <Save className="w-4 h-4" /> SAVE GAME
                  </button>
                  <button onClick={() => setPauseView('load')} className="w-full py-3 bg-slate-800/80 hover:bg-slate-700 border border-slate-700 rounded font-bold tracking-widest text-slate-300 transition-all flex items-center justify-center gap-2">
                    <Download className="w-4 h-4" /> LOAD GAME
                  </button>
                  <button onClick={() => setPauseView('settings')} className="w-full py-3 bg-slate-800/80 hover:bg-slate-700 border border-slate-700 rounded font-bold tracking-widest text-slate-300 transition-all flex items-center justify-center gap-2">
                    <Settings className="w-4 h-4" /> SETTINGS
                  </button>
                  <button className="w-full py-3 mt-4 bg-red-950/30 hover:bg-red-900/50 border border-red-900/50 rounded font-bold tracking-widest text-red-400 transition-all flex items-center justify-center gap-2">
                    <LogOut className="w-4 h-4" /> QUIT TO MAIN MENU
                  </button>
                </div>
              )}

              {(pauseView === 'save' || pauseView === 'load') && (
                <div className="flex flex-col mt-2">
                  <div className="flex justify-between items-center mb-4 border-b border-slate-800 pb-2">
                    <span className="font-black text-cyan-400 tracking-widest text-lg">
                      {pauseView === 'save' ? 'SAVE GAME' : 'LOAD GAME'}
                    </span>
                    <button onClick={() => setPauseView('main')} className="text-slate-400 hover:text-white text-xs font-bold tracking-widest transition-colors flex items-center gap-1">
                      &larr; BACK
                    </button>
                  </div>
                  
                  <div className="flex flex-col gap-3 max-h-[300px] overflow-y-auto custom-scrollbar pr-2">
                    {saveSlots.map(slot => (
                      <button 
                        key={slot.id} 
                        className={`flex flex-col text-left p-3 border rounded transition-all group ${
                          slot.country !== 'Empty' 
                            ? 'bg-slate-800/50 border-slate-700 hover:bg-slate-800 hover:border-cyan-500' 
                            : 'bg-slate-900/50 border-slate-800 hover:bg-slate-800/80 hover:border-slate-600 border-dashed'
                        }`}
                      >
                        <div className="flex justify-between items-end mb-1 w-full">
                          <span className={`font-black tracking-wide ${slot.country !== 'Empty' ? 'text-slate-200 group-hover:text-cyan-300' : 'text-slate-600'}`}>
                            {slot.name}
                          </span>
                          <span className="text-[10px] text-slate-500">{slot.date}</span>
                        </div>
                        {slot.country !== 'Empty' ? (
                          <div className="text-[11px] text-slate-400 flex items-center gap-3 mt-1">
                            <span className="flex items-center gap-1"><Globe className="w-3 h-3 text-cyan-500"/> {slot.country}</span>
                            <span className="text-slate-600">|</span>
                            <span className={`font-bold ${slot.diff === 'Hard' ? 'text-red-400' : 'text-amber-400'}`}>{slot.diff}</span>
                            <span className="text-slate-600">|</span>
                            <span className="flex items-center gap-1"><Clock className="w-3 h-3 text-slate-500"/> {slot.time}</span>
                          </div>
                        ) : (
                          <div className="text-xs text-slate-600 italic mt-1">Empty Slot</div>
                        )}
                      </button>
                    ))}
                  </div>
                </div>
              )}

              {pauseView === 'settings' && (
                <div className="flex flex-col">
                  <div className="flex justify-between items-center mb-4 border-b border-slate-800 pb-2">
                    <span className="font-black text-cyan-400 tracking-widest text-lg flex items-center gap-2">
                      <Settings className="w-5 h-5" /> SYSTEM SETTINGS
                    </span>
                  </div>
                  
                  <div className="flex flex-col gap-4 max-h-[350px] overflow-y-auto custom-scrollbar pr-2 pb-2">
                    <div className="flex flex-col gap-3">
                      <div className="text-[10px] font-bold text-slate-500 tracking-widest border-b border-slate-800 pb-1">AUDIO</div>
                      <div className="flex flex-col gap-1 bg-slate-900/50 p-3 rounded border border-slate-800">
                        <div className="flex justify-between font-bold text-slate-300 text-xs tracking-widest">
                          <span>MUSIC VOLUME</span><span className="text-cyan-400">{musicVol}%</span>
                        </div>
                        <input type="range" min="0" max="100" value={musicVol} onChange={(e) => setMusicVol(e.target.value)} className="accent-cyan-500 mt-2 cursor-pointer" />
                      </div>
                      <div className="flex flex-col gap-1 bg-slate-900/50 p-3 rounded border border-slate-800">
                        <div className="flex justify-between font-bold text-slate-300 text-xs tracking-widest">
                          <span>SFX VOLUME</span><span className="text-cyan-400">{sfxVol}%</span>
                        </div>
                        <input type="range" min="0" max="100" value={sfxVol} onChange={(e) => setSfxVol(e.target.value)} className="accent-cyan-500 mt-2 cursor-pointer" />
                      </div>
                    </div>

                    <div className="flex flex-col gap-3 mt-2">
                      <div className="text-[10px] font-bold text-slate-500 tracking-widest border-b border-slate-800 pb-1">VIDEO</div>
                      <ToggleSwitch label="FULLSCREEN" checked={isFullscreen} onChange={setIsFullscreen} />
                      <div className="flex justify-between items-center bg-slate-900/50 p-3 rounded border border-slate-800">
                        <span className="font-bold text-slate-300 text-xs tracking-widest">RESOLUTION</span>
                        <select value={resolution} onChange={e => setResolution(e.target.value)} className="bg-slate-800 border border-slate-700 text-cyan-400 rounded px-2 py-1 text-xs font-bold outline-none cursor-pointer hover:border-cyan-500 transition-colors">
                          <option>1280x720</option>
                          <option>1920x1080</option>
                          <option>2560x1440</option>
                          <option>3840x2160</option>
                        </select>
                      </div>
                      <ToggleSwitch label="VSYNC" checked={vSync} onChange={setVSync} />
                    </div>

                    <div className="flex flex-col gap-3 mt-2">
                      <div className="text-[10px] font-bold text-slate-500 tracking-widest border-b border-slate-800 pb-1">GAMEPLAY</div>
                      <div className="flex justify-between items-center bg-slate-900/50 p-3 rounded border border-slate-800">
                        <span className="font-bold text-slate-300 text-xs tracking-widest">DEFAULT GAME SPEED</span>
                        <select value={defaultSpeed} onChange={e => setDefaultSpeed(e.target.value)} className="bg-slate-800 border border-slate-700 text-cyan-400 rounded px-2 py-1 text-xs font-bold outline-none cursor-pointer hover:border-cyan-500 transition-colors">
                          <option>Slow</option>
                          <option>Normal</option>
                          <option>Fast</option>
                        </select>
                      </div>
                      <ToggleSwitch label="SHOW INFLUENCE DRIFT" checked={showDrift} onChange={setShowDrift} />
                      <button className="flex items-center justify-between bg-slate-900/50 hover:bg-slate-800 p-3 rounded border border-slate-800 hover:border-amber-500/50 transition-colors group mt-1">
                        <span className="font-bold text-slate-300 group-hover:text-amber-400 text-xs tracking-widest transition-colors">RESET TUTORIAL TIPS</span>
                        <RotateCcw className="w-4 h-4 text-slate-500 group-hover:text-amber-400 transition-colors" />
                      </button>
                    </div>

                  </div>

                  <div className="flex gap-3 mt-4 border-t border-slate-800 pt-4">
                    <button onClick={() => setPauseView('main')} className="flex-1 py-3 bg-slate-800 hover:bg-slate-700 border border-slate-700 rounded font-bold tracking-widest text-slate-300 transition-all text-xs">
                      BACK
                    </button>
                    <button onClick={() => setPauseView('main')} className="flex-1 py-3 bg-cyan-900 hover:bg-cyan-800 border border-cyan-700 rounded font-black tracking-widest text-cyan-200 transition-all shadow-[0_0_15px_rgba(6,182,212,0.2)] text-xs">
                      APPLY CHANGES
                    </button>
                  </div>
                </div>
              )}

            </div>
          </div>
        </div>
      )}

      <style dangerouslySetInnerHTML={{__html: `
        @keyframes slideUp { 0% { transform: translateY(100%); opacity: 0; } 100% { transform: translateY(0); opacity: 1; } }
        @keyframes slideDown { 0% { transform: translateY(-20px); opacity: 0; } 100% { transform: translateY(0); opacity: 1; } }
        @keyframes fadeIn { 0% { opacity: 0; } 100% { opacity: 1; } }
        .custom-scrollbar::-webkit-scrollbar { width: 4px; height: 4px; }
        .custom-scrollbar::-webkit-scrollbar-track { background: rgba(15, 23, 42, 0.5); }
        .custom-scrollbar::-webkit-scrollbar-thumb { background: rgba(6, 182, 212, 0.3); border-radius: 4px; }
        .custom-scrollbar::-webkit-scrollbar-thumb:hover { background: rgba(6, 182, 212, 0.6); }
      `}} />
    </div>
  );
};

export default App;