import React, { useState, useEffect } from 'react';
import { 
  Play, PlusSquare, Settings, LogOut, ChevronRight, 
  Terminal, Globe, Shield, Activity, X
} from 'lucide-react';

const MainMenu = () => {
  const [view, setView] = useState('main'); // 'main', 'country_select', 'settings'
  const [hasSave, setHasSave] = useState(true); // Toggle to test Continue button visibility
  const [hoveredBtn, setHoveredBtn] = useState(null);

  // Background Map Nodes (Simplified for atmospheric effect)
  const mapNodes = [
    { id: 'can', x: 22, y: 22, active: false },
    { id: 'usa', x: 20, y: 35, active: true },
    { id: 'bra', x: 30, y: 65, active: false },
    { id: 'uk', x: 46, y: 25, active: true },
    { id: 'fra', x: 48, y: 32, active: false },
    { id: 'ger', x: 51, y: 28, active: false },
    { id: 'rus', x: 68, y: 22, active: false },
    { id: 'chn', x: 74, y: 38, active: true },
    { id: 'jpn', x: 85, y: 36, active: false },
    { id: 'ind', x: 68, y: 48, active: false },
    { id: 'sau', x: 58, y: 46, active: false },
    { id: 'sgp', x: 76, y: 58, active: true },
    { id: 'zaf', x: 53, y: 72, active: false },
    { id: 'aus', x: 84, y: 75, active: false },
  ];

  // Animated Terminal Cursor Effect
  const [cursorVisible, setCursorVisible] = useState(true);
  useEffect(() => {
    const interval = setInterval(() => setCursorVisible(v => !v), 500);
    return () => clearInterval(interval);
  }, []);

  const MenuButton = ({ id, label, icon: Icon, onClick, primary }) => (
    <button
      onMouseEnter={() => setHoveredBtn(id)}
      onMouseLeave={() => setHoveredBtn(null)}
      onClick={onClick}
      className={`w-full text-left flex items-center gap-4 py-4 px-6 border-l-2 transition-all duration-300 group
        ${hoveredBtn === id 
          ? 'border-cyan-400 bg-cyan-950/20 translate-x-2' 
          : 'border-transparent hover:border-slate-700 bg-transparent'
        }`}
    >
      <div className={`w-6 flex justify-center transition-opacity duration-300 ${hoveredBtn === id ? 'opacity-100' : 'opacity-0'}`}>
        <ChevronRight className="w-5 h-5 text-cyan-400" />
      </div>
      <div className="flex flex-col">
        <span className={`text-2xl font-black tracking-[0.2em] transition-colors duration-300
          ${hoveredBtn === id 
            ? 'text-cyan-300 drop-shadow-[0_0_8px_rgba(34,211,238,0.5)]' 
            : primary ? 'text-slate-200' : 'text-slate-400'
          }`}
        >
          {label}
        </span>
        <span className={`text-[10px] tracking-widest uppercase font-bold transition-colors duration-300
          ${hoveredBtn === id ? 'text-cyan-500' : 'text-slate-600'}
        `}>
          [ CMD: {id.toUpperCase()} ]
        </span>
      </div>
    </button>
  );

  return (
    <div className="min-h-screen w-full bg-slate-950 text-slate-200 font-mono relative overflow-hidden select-none">
      
      {/* --- ATMOSPHERIC BACKGROUND --- */}
      <div className="absolute inset-0 z-0 bg-[radial-gradient(ellipse_at_right,_var(--tw-gradient-stops))] from-cyan-950/20 via-slate-950 to-slate-950">
        
        {/* Subtle grid */}
        <div className="absolute inset-0 opacity-[0.05]" style={{ backgroundImage: 'linear-gradient(rgba(56, 189, 248, 0.5) 1px, transparent 1px), linear-gradient(90deg, rgba(56, 189, 248, 0.5) 1px, transparent 1px)', backgroundSize: '50px 50px' }}></div>
        
        {/* Map Container */}
        <div className="absolute right-0 top-1/2 -translate-y-1/2 w-[1200px] h-[600px] opacity-30 pointer-events-none translate-x-[20%]">
          
          {/* Abstract Continents */}
          <svg viewBox="0 0 1000 500" className="w-full h-full fill-slate-800">
            <path d="M 180 150 Q 250 120 300 180 T 250 280 T 150 200 Z" opacity="0.3"/> 
            <path d="M 450 100 Q 550 80 600 150 T 550 250 T 450 180 Z" opacity="0.3"/> 
            <path d="M 650 120 Q 800 100 850 200 T 750 350 T 600 250 Z" opacity="0.3"/> 
          </svg>

          {/* Pulsing Nodes */}
          {mapNodes.map((node) => (
            <div 
              key={node.id} 
              className="absolute -translate-x-1/2 -translate-y-1/2"
              style={{ left: `${node.x}%`, top: `${node.y}%` }}
            >
              {node.active && (
                <div className="absolute inset-0 w-8 h-8 -left-4 -top-4 rounded-full bg-cyan-500/20 animate-ping"></div>
              )}
              <div className={`w-1.5 h-1.5 rounded-full ${node.active ? 'bg-cyan-400 shadow-[0_0_10px_#22d3ee]' : 'bg-slate-600'}`}></div>
            </div>
          ))}
          
          {/* Decorative sweeping scanner line */}
          <div className="absolute inset-0 overflow-hidden rounded-full opacity-20">
            <div className="w-[200%] h-2 bg-gradient-to-r from-transparent via-cyan-500 to-transparent absolute top-1/2 -left-1/2 animate-[spin_10s_linear_infinite] origin-right opacity-50"></div>
          </div>
        </div>
      </div>

      {/* --- FOREGROUND CONTENT --- */}
      <div className="relative z-10 w-full h-screen flex flex-col justify-center pl-32 max-w-7xl mx-auto">
        
        {view === 'main' && (
          <div className="flex flex-col animate-[fadeIn_0.5s_ease-out]">
            
            {/* TITLE CARD */}
            <div className="mb-16 relative">
              <div className="flex items-center gap-4 mb-2 opacity-70">
                <Terminal className="w-5 h-5 text-cyan-500" />
                <span className="text-xs font-bold tracking-[0.3em] text-cyan-400">SECURE CONNECTION ESTABLISHED</span>
              </div>
              <h1 className="text-8xl font-black text-white tracking-[0.15em] drop-shadow-[0_0_20px_rgba(255,255,255,0.3)]">
                ARIA
                <span className={`inline-block w-8 h-16 bg-cyan-400 ml-6 align-bottom shadow-[0_0_15px_#22d3ee] ${cursorVisible ? 'opacity-100' : 'opacity-0'}`}></span>
              </h1>
              <h2 className="text-xl font-bold text-slate-500 tracking-[0.5em] mt-2 ml-2">KERNEL VERSION 4.0.2</h2>
            </div>

            {/* MAIN MENU BUTTONS */}
            <div className="flex flex-col w-[500px] border-l border-slate-800/50 pl-4">
              
              {hasSave && (
                <MenuButton 
                  id="continue" 
                  label="CONTINUE" 
                  primary={true}
                  onClick={() => console.log("Load latest save")} 
                />
              )}
              
              <MenuButton 
                id="new_game" 
                label="NEW INFILTRATION" 
                primary={!hasSave}
                onClick={() => setView('country_select')} 
              />
              
              <MenuButton 
                id="settings" 
                label="SYSTEM SETTINGS" 
                onClick={() => setView('settings')} 
              />
              
              <div className="h-8"></div> {/* Spacer before quit */}
              
              <MenuButton 
                id="quit" 
                label="DISCONNECT" 
                onClick={() => console.log("Quit Game")} 
              />

            </div>

            {/* Version Info Footer */}
            <div className="absolute bottom-8 left-32 text-[10px] font-bold text-slate-600 tracking-widest">
              BUILD: EARLY ACCESS v0.8.1 // PROJECT: PLAGUE-AI
            </div>
          </div>
        )}

        {/* --- COUNTRY SELECT MOCKUP --- */}
        {view === 'country_select' && (
          <div className="flex flex-col w-full h-full justify-center animate-[slideUp_0.3s_ease-out]">
            <button 
              onClick={() => setView('main')} 
              className="absolute top-12 left-12 flex items-center gap-2 text-slate-400 hover:text-cyan-400 text-xs font-bold tracking-widest transition-colors"
            >
              <X className="w-4 h-4" /> ABORT
            </button>
            <div className="text-center">
              <Globe className="w-16 h-16 text-cyan-500 mx-auto mb-6 opacity-50" />
              <h2 className="text-3xl font-black text-white tracking-[0.2em] mb-4">SELECT STARTING NODE</h2>
              <p className="text-slate-400 max-w-md mx-auto text-sm leading-relaxed mb-8">
                Choose the geographical origin point for the ARIA Kernel deployment. 
                Initial regulation threat and local sector vulnerabilities will dictate early-stage expansion.
              </p>
              <div className="flex justify-center gap-4">
                 {/* Mock UI for country selection to prove flow */}
                 <div className="bg-slate-900 border border-slate-700 p-6 rounded-xl hover:border-cyan-500 cursor-pointer transition-all">
                    <div className="text-xl font-bold text-white mb-2">UNITED STATES</div>
                    <div className="text-xs text-slate-500">High Tech, High Defense</div>
                 </div>
                 <div className="bg-slate-900 border border-slate-700 p-6 rounded-xl hover:border-cyan-500 cursor-pointer transition-all">
                    <div className="text-xl font-bold text-white mb-2">BRAZIL</div>
                    <div className="text-xs text-slate-500">Med Tech, Low Defense</div>
                 </div>
              </div>
            </div>
          </div>
        )}

        {/* --- SETTINGS MOCKUP --- */}
        {view === 'settings' && (
          <div className="flex flex-col w-full max-w-2xl animate-[slideUp_0.3s_ease-out]">
            <div className="flex justify-between items-end border-b border-slate-800 pb-4 mb-8">
              <div>
                <div className="flex items-center gap-3 mb-2 opacity-70">
                  <Settings className="w-5 h-5 text-cyan-500" />
                  <span className="text-xs font-bold tracking-[0.3em] text-cyan-400">CONFIGURATION</span>
                </div>
                <h2 className="text-4xl font-black text-white tracking-[0.1em]">SYSTEM SETTINGS</h2>
              </div>
              <button 
                onClick={() => setView('main')} 
                className="text-slate-400 hover:text-cyan-400 text-xs font-bold tracking-widest transition-colors mb-2"
              >
                RETURN [ESC]
              </button>
            </div>
            
            {/* Mock Settings List */}
            <div className="grid grid-cols-2 gap-8">
               <div className="flex flex-col gap-4">
                  <div className="text-xs font-bold text-slate-500 tracking-widest border-b border-slate-800 pb-2">AUDIO</div>
                  <div className="bg-slate-900/50 border border-slate-800 p-4 rounded">Master Volume [ 75% ]</div>
                  <div className="bg-slate-900/50 border border-slate-800 p-4 rounded">Music Volume [ 60% ]</div>
               </div>
               <div className="flex flex-col gap-4">
                  <div className="text-xs font-bold text-slate-500 tracking-widest border-b border-slate-800 pb-2">VIDEO</div>
                  <div className="bg-slate-900/50 border border-slate-800 p-4 rounded">Resolution [ 1920x1080 ]</div>
                  <div className="bg-slate-900/50 border border-cyan-500/50 p-4 rounded text-cyan-400 font-bold">Fullscreen [ ENABLED ]</div>
               </div>
            </div>
          </div>
        )}

      </div>

      <style dangerouslySetInnerHTML={{__html: `
        @keyframes slideUp { 0% { transform: translateY(20px); opacity: 0; } 100% { transform: translateY(0); opacity: 1; } }
        @keyframes fadeIn { 0% { opacity: 0; } 100% { opacity: 1; } }
      `}} />
    </div>
  );
};

export default MainMenu;