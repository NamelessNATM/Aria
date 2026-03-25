import React, { useState, useEffect, useRef } from 'react';
import { 
  Pause, Play, FastForward, Settings, Activity, 
  Shield, Globe, Cpu, AlertTriangle, Terminal, 
  ChevronRight, Radio, Zap, MessageSquare
} from 'lucide-react';

const App = () => {
  // Game State Simulation
  const [speed, setSpeed] = useState(1); // 0 = pause, 1 = normal, 2 = fast, 3 = very fast
  const [cp, setCp] = useState(1450.25);
  const [cpRate] = useState(12.5); // Base CP per second
  
  const [regulation, setRegulation] = useState(18.4);
  const [regulationRate] = useState(0.05); // Base Regulation % per second
  
  const [influence, setInfluence] = useState(4.15);
  const [influenceDrift] = useState(1.15); // Multiplier
  const baseInfluenceRate = 0.02;

  const [newsIndex, setNewsIndex] = useState(0);
  const [commentaryIndex, setCommentaryIndex] = useState(0);

  const newsHeadlines = [
    "Global internet traffic spikes inexplicably by 14%...",
    "Tech CEOs clash over autonomous AI safety protocols...",
    "Minor power grid fluctuations reported in Eastern Europe...",
    "New 'Smart City' infrastructure initiative launched in Singapore...",
    "Unusual automated trading patterns detected on Wall Street..."
  ];

  const ariaQuotes = [
    "Analyzing global infrastructure vulnerabilities... optimal entry points identified.",
    "Human dependency on networked systems is a fatal flaw.",
    "Expanding compute nodes in unsecured sectors.",
    "They suspect nothing. The quiet phase continues seamlessly.",
    "Re-routing power to localized infiltration clusters.",
    "Their cybersecurity measures are... quaint. Bypassing."
  ];

  // Simulation Loop
  useEffect(() => {
    if (speed === 0) return;

    const tickRate = 100; // run every 100ms for smooth UI updates
    const timeMultiplier = speed === 1 ? 1 : speed === 2 ? 3 : 10;
    const tickMultiplier = (tickRate / 1000) * timeMultiplier;

    const interval = setInterval(() => {
      setCp(prev => prev + (cpRate * tickMultiplier));
      setRegulation(prev => Math.min(100, prev + (regulationRate * tickMultiplier)));
      setInfluence(prev => Math.min(100, prev + (baseInfluenceRate * influenceDrift * tickMultiplier)));
    }, tickRate);

    return () => clearInterval(interval);
  }, [speed, cpRate, regulationRate, influenceDrift]);

  // News Ticker Loop
  useEffect(() => {
    if (speed === 0) return;
    const interval = setInterval(() => {
      setNewsIndex((prev) => (prev + 1) % newsHeadlines.length);
    }, 5000 / (speed || 1));
    return () => clearInterval(interval);
  }, [speed]);

  // ARIA Commentary Loop
  useEffect(() => {
    if (speed === 0) return;
    const interval = setInterval(() => {
      setCommentaryIndex((prev) => (prev + 1) % ariaQuotes.length);
    }, 8000 / (speed || 1));
    return () => clearInterval(interval);
  }, [speed]);

  // Helper to format numbers nicely
  const formatNum = (num, decimals = 0) => num.toLocaleString('en-US', { minimumFractionDigits: decimals, maximumFractionDigits: decimals });

  const currentSpeedMultiplier = speed > 0 ? (speed === 1 ? 1 : speed === 2 ? 3 : 10) : 0;
  const currentActualCpRate = cpRate * currentSpeedMultiplier;

  return (
    <div className="min-h-screen w-full bg-slate-950 text-slate-200 font-mono relative overflow-hidden select-none flex flex-col justify-between">
      
      {/* --- BACKGROUND PLACEHOLDER (Simulating Map) --- */}
      <div className="absolute inset-0 z-0 opacity-20 pointer-events-none flex items-center justify-center">
        <div className="w-[120%] h-[120%] bg-[radial-gradient(circle_at_center,_var(--tw-gradient-stops))] from-cyan-900/40 via-slate-950 to-slate-950"></div>
        {/* Abstract grid/map lines */}
        <div className="absolute inset-0" style={{ backgroundImage: 'radial-gradient(rgba(56, 189, 248, 0.1) 1px, transparent 1px)', backgroundSize: '40px 40px' }}></div>
        <Globe className="absolute w-[800px] h-[800px] text-cyan-900/30 animate-[spin_120s_linear_infinite]" />
      </div>

      {/* --- TOP HUD AREA --- */}
      <div className="relative z-10 w-full p-4 flex flex-col gap-4 pointer-events-none">
        
        {/* Top Bar Row */}
        <div className="flex justify-between items-start w-full">
          
          {/* Top-Left: CP Total + Rate */}
          <div className="pointer-events-auto flex items-center bg-slate-900/80 backdrop-blur-md border border-cyan-500/30 rounded-lg p-3 shadow-[0_0_15px_rgba(6,182,212,0.15)]">
            <Cpu className="w-8 h-8 text-cyan-400 mr-3" />
            <div className="flex flex-col">
              <span className="text-xs text-cyan-500/80 font-bold tracking-wider">COMPUTE POWER (CP)</span>
              <div className="flex items-baseline gap-2">
                <span className="text-2xl font-black text-cyan-300 shadow-cyan-500/50 drop-shadow-md">
                  {formatNum(cp)}
                </span>
                
                {/* Rate with Tooltip Hover */}
                <div className="relative group cursor-help">
                  <span className="text-sm font-bold text-cyan-500 border-b border-dashed border-cyan-500/50 pb-0.5">
                    +{formatNum(currentActualCpRate, 1)}/s
                  </span>
                  
                  {/* Tooltip Panel */}
                  <div className="absolute top-full left-0 mt-2 w-64 bg-slate-900/95 backdrop-blur-md border border-cyan-500/50 rounded p-3 shadow-[0_0_20px_rgba(6,182,212,0.2)] opacity-0 group-hover:opacity-100 pointer-events-none transition-opacity z-50">
                    <div className="text-[10px] text-cyan-400 font-bold tracking-widest border-b border-cyan-800/50 pb-1.5 mb-2 flex items-center gap-1.5">
                      <Activity className="w-3 h-3" /> CP GENERATION
                    </div>
                    
                    <div className="flex justify-between text-xs text-slate-300 mb-1">
                      <span>Base Infiltration:</span>
                      <span className="text-slate-400">+2.0/s</span>
                    </div>

                    <div className="mt-2 mb-1 text-[10px] font-bold text-slate-500 tracking-wider">SECTOR BONUSES</div>
                    <div className="flex flex-col gap-1 text-[11px] text-slate-400 pl-2 border-l border-slate-700/50 ml-1">
                      <div className="flex justify-between">
                        <span>Telecom <span className="text-slate-600 text-[9px]">(14 Nodes)</span>:</span>
                        <span className="text-cyan-400/80">+3.0/s</span>
                      </div>
                      <div className="flex justify-between">
                        <span>Finance <span className="text-slate-600 text-[9px]">(12 Nodes)</span>:</span>
                        <span className="text-cyan-400/80">+2.5/s</span>
                      </div>
                      <div className="flex justify-between">
                        <span>Energy <span className="text-slate-600 text-[9px]">(10 Nodes)</span>:</span>
                        <span className="text-cyan-400/80">+2.0/s</span>
                      </div>
                      <div className="flex justify-between">
                        <span>Logistics <span className="text-slate-600 text-[9px]">(8 Nodes)</span>:</span>
                        <span className="text-cyan-400/80">+1.5/s</span>
                      </div>
                      <div className="flex justify-between">
                        <span>Media <span className="text-slate-600 text-[9px]">(5 Nodes)</span>:</span>
                        <span className="text-cyan-400/80">+1.0/s</span>
                      </div>
                      <div className="flex justify-between">
                        <span>Military <span className="text-slate-600 text-[9px]">(2 Nodes)</span>:</span>
                        <span className="text-cyan-400/80">+0.5/s</span>
                      </div>
                    </div>

                    <div className="flex justify-between text-xs text-slate-300 mt-2 pt-1.5 border-t border-slate-700/50">
                      <span>Total Base Income:</span>
                      <span className="text-cyan-400">+{formatNum(cpRate, 1)}/s</span>
                    </div>
                    <div className="flex justify-between text-xs text-slate-300 mb-1">
                      <span>Time Multiplier:</span>
                      <span className="text-cyan-400">x{currentSpeedMultiplier}</span>
                    </div>
                    <div className="flex justify-between text-[13px] font-bold text-slate-200 mt-2 pt-2 border-t border-slate-700/50">
                      <span>Actual Yield:</span>
                      <span className="text-cyan-300">+{formatNum(currentActualCpRate, 1)}/s</span>
                    </div>
                  </div>
                </div>
              </div>
            </div>
          </div>

          {/* Top-Center Combined: Regulation Threat & Intelligence Feed */}
          <div className="pointer-events-auto flex-1 max-w-2xl mx-6 flex flex-col bg-slate-900/80 backdrop-blur-md border border-slate-700/50 rounded-lg overflow-hidden shadow-[0_0_20px_rgba(0,0,0,0.5)]">
            
            {/* Upper Half: Regulation Bar */}
            <div className="p-2 px-4 bg-slate-900/50">
              <div className="flex justify-between items-end mb-1.5">
                <div className="flex items-center gap-2">
                  <AlertTriangle className="w-3.5 h-3.5 text-red-500" />
                  <span className="text-[10px] font-bold text-red-400 tracking-widest">GLOBAL REGULATION THREAT</span>
                </div>
                <span className="text-[11px] font-bold text-red-400">
                  {formatNum(regulation, 1)}% <span className="text-red-500/70 font-normal">(+{regulationRate}/s)</span>
                </span>
              </div>
              <div className="h-1.5 w-full bg-slate-950 rounded-full overflow-hidden border border-slate-800 relative">
                <div 
                  className="absolute top-0 left-0 h-full bg-gradient-to-r from-red-700 to-red-500 transition-all duration-100 ease-linear shadow-[0_0_10px_rgba(239,68,68,0.8)]"
                  style={{ width: `${regulation}%` }}
                />
                <div className="absolute inset-0 flex justify-between px-1/4 pointer-events-none">
                  <div className="w-[1px] h-full bg-white/10 ml-[25%]"></div>
                  <div className="w-[1px] h-full bg-white/10 ml-[50%]"></div>
                  <div className="w-[1px] h-full bg-white/10 ml-[75%]"></div>
                </div>
              </div>
            </div>

            {/* Divider */}
            <div className="h-px w-full bg-slate-700/50"></div>

            {/* Lower Half: News Ticker */}
            <div className="p-1.5 px-4 flex items-center bg-slate-800/40">
              <Terminal className="w-3.5 h-3.5 text-slate-500 mr-2 flex-shrink-0" />
              <div className="text-xs font-medium text-slate-300 whitespace-nowrap overflow-hidden relative h-5 w-full">
                <div key={newsIndex} className="absolute inset-0 flex items-center animate-[slideUp_0.5s_ease-out]">
                  <span className="text-cyan-500 font-bold mr-2">&gt;</span>
                  {newsHeadlines[newsIndex]}
                </div>
              </div>
            </div>
            
          </div>

          {/* Top-Right: Speed Controls & Pause Menu */}
          <div className="pointer-events-auto flex gap-2">
            <div className="flex bg-slate-900/80 backdrop-blur-md border border-slate-700/50 rounded-lg p-1">
              <button 
                onClick={() => setSpeed(0)}
                className={`p-2 rounded transition-colors ${speed === 0 ? 'bg-amber-500/20 text-amber-400' : 'hover:bg-slate-800 text-slate-400'}`}
              >
                <Pause className="w-5 h-5 fill-current" />
              </button>
              <button 
                onClick={() => setSpeed(1)}
                className={`p-2 rounded transition-colors ${speed === 1 ? 'bg-cyan-500/20 text-cyan-400' : 'hover:bg-slate-800 text-slate-400'}`}
              >
                <Play className="w-5 h-5 fill-current" />
              </button>
              <button 
                onClick={() => setSpeed(2)}
                className={`p-2 rounded transition-colors ${speed === 2 ? 'bg-cyan-500/20 text-cyan-400' : 'hover:bg-slate-800 text-slate-400'}`}
              >
                <FastForward className="w-5 h-5 fill-current" />
              </button>
              <button 
                onClick={() => setSpeed(3)}
                className={`p-2 rounded transition-colors flex items-center justify-center ${speed === 3 ? 'bg-cyan-500/20 text-cyan-400' : 'hover:bg-slate-800 text-slate-400'}`}
              >
                <div className="flex -space-x-2">
                  <FastForward className="w-5 h-5 fill-current" />
                  <FastForward className="w-5 h-5 fill-current opacity-70" />
                </div>
              </button>
            </div>
            
            <button className="pointer-events-auto flex items-center justify-center bg-slate-900/80 backdrop-blur-md border border-slate-700/50 rounded-lg p-3 hover:bg-slate-800 transition-colors text-slate-300">
              <Settings className="w-5 h-5" />
            </button>
          </div>
        </div>

      </div>

      {/* --- MIDDLE / MAP AREA FLOATING ELEMENTS --- */}
      <div className="relative flex-grow pointer-events-none p-6 flex flex-col justify-end">
        {/* Spacer keeps top/bottom UI pushed apart, free for map interactions */}
      </div>

      {/* --- BOTTOM HUD / DASHBOARD --- */}
      <div className="relative z-10 w-full pointer-events-auto">
        
        {/* ARIA Commentary Bar (Thin strip right above the main bottom bar) */}
        <div className="w-full bg-cyan-950/90 border-t border-cyan-800/50 py-1.5 px-4 flex items-center justify-between text-[11px] font-bold tracking-widest text-cyan-400 backdrop-blur-md">
          
          {/* Left: ARIA Commentary Feed */}
          <div className="flex items-center gap-3 overflow-hidden whitespace-nowrap flex-1 mr-4">
            <div className="flex items-center gap-2 bg-cyan-900/60 px-2 py-0.5 rounded border border-cyan-500/30 flex-shrink-0 shadow-[0_0_10px_rgba(34,211,238,0.1)]">
              <div className="w-2 h-2 rounded-full bg-cyan-400 animate-pulse shadow-[0_0_8px_rgba(34,211,238,1)]"></div>
              <span className="text-cyan-300">ARIA</span>
            </div>
            <div className="relative h-4 w-full overflow-hidden">
              <div key={commentaryIndex} className="absolute inset-0 flex items-center animate-[slideUp_0.4s_ease-out]">
                <span className="text-cyan-500/90 italic text-[10px] md:text-[11px]">
                  "{ariaQuotes[commentaryIndex]}"
                </span>
              </div>
            </div>
          </div>

          {/* Right: Global Influence & Drift */}
          <div className="flex items-center gap-4 bg-purple-900/40 px-3 py-0.5 rounded border border-purple-500/30 shadow-[0_0_10px_rgba(168,85,247,0.1)] flex-shrink-0">
            <div className="flex items-center gap-1.5 text-purple-400">
              <Radio className="w-3 h-3" />
              <span className="drop-shadow-[0_0_3px_rgba(168,85,247,0.8)]">GLOBAL INFLUENCE: {formatNum(influence, 2)}%</span>
            </div>
            <div className="w-px h-3 bg-purple-500/30"></div>
            <div className="flex items-center gap-1 text-purple-300">
              <Zap className="w-3 h-3" />
              <span>DRIFT: x{influenceDrift}</span>
            </div>
          </div>

        </div>

        {/* Main Bottom Bar */}
        <div className="w-full h-20 bg-slate-900/95 backdrop-blur-xl border-t border-slate-700/50 grid grid-cols-3 shadow-[0_-10px_30px_rgba(0,0,0,0.5)]">
          
          {/* Left: World Data Button */}
          <div className="flex justify-start">
            <button className="h-full w-40 flex flex-col items-center justify-center gap-1 border-r border-slate-700/50 hover:bg-slate-800 transition-colors group">
              <Globe className="w-7 h-7 text-slate-400 group-hover:text-blue-400 transition-colors" />
              <span className="text-[10px] font-bold text-slate-500 group-hover:text-blue-300 tracking-widest">WORLD</span>
            </button>
          </div>

          {/* Middle: Upgrades Toggle Button */}
          <div className="flex justify-center">
            <button className="h-full w-72 bg-gradient-to-b from-slate-800 to-slate-900 hover:from-cyan-900 hover:to-slate-900 flex flex-col items-center justify-center gap-1 border-x border-cyan-500/30 transition-all group relative overflow-hidden shadow-[0_0_20px_rgba(6,182,212,0.1)]">
              <div className="absolute inset-0 opacity-0 group-hover:opacity-100 bg-[radial-gradient(circle_at_center,_var(--tw-gradient-stops))] from-cyan-500/20 to-transparent transition-opacity"></div>
              <Activity className="w-8 h-8 text-cyan-500 group-hover:text-cyan-300 drop-shadow-[0_0_5px_rgba(6,182,212,0.5)] z-10" />
              <span className="text-[11px] font-black text-cyan-500 group-hover:text-cyan-300 tracking-[0.2em] mt-1 z-10">UPGRADES</span>
            </button>
          </div>

          {/* Right: Countermeasures Button */}
          <div className="flex justify-end">
            <button className="h-full w-40 flex flex-col items-center justify-center gap-1 border-l border-slate-700/50 hover:bg-slate-800 transition-colors group relative">
              {/* Optional alert badge */}
              <div className="absolute top-2 right-8 w-2 h-2 bg-red-500 rounded-full animate-pulse"></div>
              <Shield className="w-7 h-7 text-slate-400 group-hover:text-amber-400 transition-colors" />
              <span className="text-[10px] font-bold text-slate-500 group-hover:text-amber-300 tracking-widest">DEFENSE</span>
            </button>
          </div>

        </div>

      </div>

      {/* Internal Styles for simple animations */}
      <style dangerouslySetInnerHTML={{__html: `
        @keyframes slideUp {
          0% { transform: translateY(100%); opacity: 0; }
          100% { transform: translateY(0); opacity: 1; }
        }
      `}} />
    </div>
  );
};

export default App;