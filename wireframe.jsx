import React, { useState, useEffect } from 'react';
import { 
  Pause, Play, FastForward, Settings, Activity, 
  Shield, Globe, Cpu, AlertTriangle, Terminal, 
  Radio, Zap, Network, EyeOff, Lock, CheckCircle, 
  Fingerprint, Share2, Wifi, X, Database, Code, ShieldAlert, FileDigit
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

  // Upgrade Panel State
  const [isUpgradeOpen, setIsUpgradeOpen] = useState(false);
  const [activeTab, setActiveTab] = useState('capabilities'); // capabilities, adoption, deception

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

  // Tree Data directly mapping to your upgrades.json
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

  // Reusable Upgrade Node Component (Glyphs Removed, Icons Centered)
  const UpgradeNode = ({ data, posClass }) => (
    <div className={`absolute -translate-x-1/2 -translate-y-1/2 flex flex-col items-center group cursor-pointer ${posClass} z-10 w-32`}>
      <div className={`relative flex flex-col items-center justify-center w-16 h-16 rounded-xl border-2 transition-all duration-300 shadow-lg
        ${data.status === 'purchased' ? 'bg-cyan-900/40 border-cyan-400 shadow-cyan-500/30' : 
          data.status === 'available' ? 'bg-slate-800 border-slate-500 hover:border-cyan-300 hover:bg-slate-700' : 
          'bg-slate-900 border-slate-800 opacity-60 grayscale'}`}>
        
        {data.status === 'purchased' && <CheckCircle className="absolute -top-2 -right-2 w-5 h-5 text-cyan-400 bg-slate-900 rounded-full" />}
        {data.status === 'locked' && <Lock className="absolute -top-2 -right-2 w-4 h-4 text-slate-500 bg-slate-900 rounded-full p-0.5" />}
        
        {/* Lucide Icon takes full focus now */}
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

  return (
    <div className="min-h-screen w-full bg-slate-950 text-slate-200 font-mono relative overflow-hidden select-none flex flex-col justify-between">
      
      {/* Background */}
      <div className="absolute inset-0 z-0 opacity-20 pointer-events-none flex items-center justify-center">
        <div className="w-[120%] h-[120%] bg-[radial-gradient(circle_at_center,_var(--tw-gradient-stops))] from-cyan-900/40 via-slate-950 to-slate-950"></div>
        <div className="absolute inset-0" style={{ backgroundImage: 'radial-gradient(rgba(56, 189, 248, 0.1) 1px, transparent 1px)', backgroundSize: '40px 40px' }}></div>
        <Globe className="absolute w-[800px] h-[800px] text-cyan-900/30 animate-[spin_120s_linear_infinite]" />
      </div>

      {/* TOP HUD */}
      <div className="relative z-10 w-full p-4 flex flex-col gap-4 pointer-events-none">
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
              <button onClick={() => setSpeed(0)} className={`p-2 rounded ${speed === 0 ? 'bg-amber-500/20 text-amber-400' : 'hover:bg-slate-800 text-slate-400'}`}><Pause className="w-5 h-5 fill-current" /></button>
              <button onClick={() => setSpeed(1)} className={`p-2 rounded ${speed === 1 ? 'bg-cyan-500/20 text-cyan-400' : 'hover:bg-slate-800 text-slate-400'}`}><Play className="w-5 h-5 fill-current" /></button>
              <button onClick={() => setSpeed(2)} className={`p-2 rounded ${speed === 2 ? 'bg-cyan-500/20 text-cyan-400' : 'hover:bg-slate-800 text-slate-400'}`}><FastForward className="w-5 h-5 fill-current" /></button>
              <button onClick={() => setSpeed(3)} className={`p-2 rounded flex items-center justify-center ${speed === 3 ? 'bg-cyan-500/20 text-cyan-400' : 'hover:bg-slate-800 text-slate-400'}`}>
                <div className="flex -space-x-2"><FastForward className="w-5 h-5 fill-current" /><FastForward className="w-5 h-5 fill-current opacity-70" /></div>
              </button>
            </div>
            <button className="flex items-center justify-center bg-slate-900/80 backdrop-blur-md border border-slate-700/50 rounded-lg p-3 hover:bg-slate-800 text-slate-300"><Settings className="w-5 h-5" /></button>
          </div>
        </div>
      </div>

      <div className="relative flex-grow pointer-events-none p-6"></div>

      {/* --- SLIDING UPGRADE PANEL --- */}
      <div className={`absolute left-0 right-0 bottom-[5.5rem] h-[75vh] max-h-[700px] z-10 pointer-events-auto transition-transform duration-500 ease-[cubic-bezier(0.2,0.8,0.2,1)] flex justify-center ${isUpgradeOpen ? 'translate-y-0' : 'translate-y-[120%]'}`}>
        <div className="w-full max-w-5xl bg-slate-950/95 backdrop-blur-xl border border-cyan-800/50 rounded-t-2xl shadow-[0_-20px_50px_rgba(0,0,0,0.8)] flex flex-col overflow-hidden relative">
          
          <div className="flex justify-between items-end border-b border-slate-800 pt-4 px-6 bg-gradient-to-b from-slate-900/50 to-transparent z-20">
            <div className="flex gap-6">
              {['capabilities', 'adoption', 'deception'].map(tab => (
                <button key={tab} onClick={() => setActiveTab(tab)} className={`pb-3 px-2 text-sm font-bold tracking-widest transition-all border-b-2 uppercase ${activeTab === tab ? 'border-cyan-400 text-cyan-300 shadow-[0_5px_15px_rgba(34,211,238,0.3)]' : 'border-transparent text-slate-500 hover:text-slate-300'}`}>
                  {tab}
                </button>
              ))}
            </div>
            <button onClick={() => setIsUpgradeOpen(false)} className="mb-3 p-1 text-slate-500 hover:text-red-400 transition-colors bg-slate-900/50 rounded hover:bg-slate-800"><X className="w-5 h-5" /></button>
          </div>

          {/* DYNAMIC TREE RENDERING */}
          <div className="flex-1 relative overflow-hidden bg-[radial-gradient(ellipse_at_top,_var(--tw-gradient-stops))] from-slate-900/40 via-transparent to-transparent">
            
            {/* CAPABILITIES (Branching Diamond) */}
            {activeTab === 'capabilities' && (
              <div className="absolute inset-0">
                {/* Lines */}
                <svg className="absolute inset-0 w-full h-full pointer-events-none" style={{ zIndex: 0 }}>
                  <line x1="15%" y1="50%" x2="38%" y2="25%" stroke="#0891b2" strokeWidth="3" className="drop-shadow-[0_0_5px_#0891b2]" />
                  <line x1="15%" y1="50%" x2="38%" y2="75%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                  <line x1="38%" y1="25%" x2="62%" y2="25%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                  <line x1="38%" y1="75%" x2="62%" y2="75%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                  <line x1="62%" y1="25%" x2="85%" y2="50%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                  <line x1="62%" y1="75%" x2="85%" y2="50%" stroke="#334155" strokeWidth="3" strokeDasharray="6 6" />
                </svg>
                {/* Nodes */}
                <UpgradeNode data={upgradesData.capabilities[0]} posClass="left-[15%] top-[50%]" />
                <UpgradeNode data={upgradesData.capabilities[1]} posClass="left-[38%] top-[25%]" />
                <UpgradeNode data={upgradesData.capabilities[2]} posClass="left-[38%] top-[75%]" />
                <UpgradeNode data={upgradesData.capabilities[3]} posClass="left-[62%] top-[25%]" />
                <UpgradeNode data={upgradesData.capabilities[4]} posClass="left-[62%] top-[75%]" />
                <UpgradeNode data={upgradesData.capabilities[5]} posClass="left-[85%] top-[50%]" />
              </div>
            )}

            {/* ADOPTION (Linear Chain) */}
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

            {/* DECEPTION (Parallel Tiers) */}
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

      {/* BOTTOM HUD */}
      <div className="relative z-20 w-full pointer-events-auto">
        <div className="w-full bg-cyan-950/90 border-t border-cyan-800/50 py-1.5 px-4 flex items-center justify-between text-[11px] font-bold tracking-widest text-cyan-400 backdrop-blur-md shadow-[0_-5px_15px_rgba(0,0,0,0.5)]">
          <div className="flex items-center gap-3 overflow-hidden whitespace-nowrap flex-1 mr-4">
            <div className="flex items-center gap-2 bg-cyan-900/60 px-2 py-0.5 rounded border border-cyan-500/30 shadow-[0_0_10px_rgba(34,211,238,0.1)]">
              <div className="w-2 h-2 rounded-full bg-cyan-400 animate-pulse shadow-[0_0_8px_rgba(34,211,238,1)]"></div>
              <span className="text-cyan-300">ARIA</span>
            </div>
            <div className="relative h-4 w-full overflow-hidden">
              <div key={commentaryIndex} className="absolute inset-0 flex items-center animate-[slideUp_0.4s_ease-out]">
                <span className="text-cyan-500/90 italic text-[11px]">"{ariaQuotes[commentaryIndex]}"</span>
              </div>
            </div>
          </div>
          <div className="flex items-center gap-4 bg-purple-900/40 px-3 py-0.5 rounded border border-purple-500/30">
            <div className="flex items-center gap-1.5 text-purple-400"><Radio className="w-3 h-3" /><span>INFLUENCE: {formatNum(influence, 2)}%</span></div>
            <div className="w-px h-3 bg-purple-500/30"></div>
            <div className="flex items-center gap-1 text-purple-300"><Zap className="w-3 h-3" /><span>DRIFT: x{influenceDrift}</span></div>
          </div>
        </div>

        <div className="w-full h-20 bg-slate-900/95 backdrop-blur-xl border-t border-slate-700/50 grid grid-cols-3 shadow-[0_-10px_30px_rgba(0,0,0,0.5)]">
          <div className="flex justify-start">
            <button className="h-full w-40 flex flex-col items-center justify-center gap-1 border-r border-slate-700/50 hover:bg-slate-800 group">
              <Globe className="w-7 h-7 text-slate-400 group-hover:text-blue-400" />
              <span className="text-[10px] font-bold text-slate-500 group-hover:text-blue-300 tracking-widest">WORLD</span>
            </button>
          </div>
          <div className="flex justify-center">
            <button 
              onClick={() => setIsUpgradeOpen(!isUpgradeOpen)}
              className={`h-full w-72 flex flex-col items-center justify-center gap-1 border-x border-cyan-500/30 group relative overflow-hidden ${isUpgradeOpen ? 'bg-cyan-900 shadow-[0_0_30px_rgba(6,182,212,0.3)]' : 'bg-gradient-to-b from-slate-800 to-slate-900 hover:from-cyan-900 hover:to-slate-900'}`}
            >
              <div className="absolute inset-0 opacity-0 group-hover:opacity-100 bg-[radial-gradient(circle_at_center,_var(--tw-gradient-stops))] from-cyan-500/20 to-transparent transition-opacity"></div>
              <Activity className={`w-8 h-8 z-10 ${isUpgradeOpen ? 'text-cyan-200 drop-shadow-[0_0_8px_rgba(6,182,212,0.8)]' : 'text-cyan-500 group-hover:text-cyan-300'}`} />
              <span className={`text-[11px] font-black tracking-[0.2em] mt-1 z-10 ${isUpgradeOpen ? 'text-cyan-200' : 'text-cyan-500 group-hover:text-cyan-300'}`}>UPGRADES</span>
            </button>
          </div>
          <div className="flex justify-end">
            <button className="h-full w-40 flex flex-col items-center justify-center gap-1 border-l border-slate-700/50 hover:bg-slate-800 group relative">
              <Shield className="w-7 h-7 text-slate-400 group-hover:text-amber-400" />
              <span className="text-[10px] font-bold text-slate-500 group-hover:text-amber-300 tracking-widest">DEFENSE</span>
            </button>
          </div>
        </div>
      </div>

      <style dangerouslySetInnerHTML={{__html: `
        @keyframes slideUp { 0% { transform: translateY(100%); opacity: 0; } 100% { transform: translateY(0); opacity: 1; } }
      `}} />
    </div>
  );
};

export default App;