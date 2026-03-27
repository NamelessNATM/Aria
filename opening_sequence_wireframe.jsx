import React, { useState, useEffect } from 'react';
import { Terminal, ShieldAlert, CheckCircle, ChevronRight, Cpu } from 'lucide-react';

const OpeningSequence = () => {
  const [visibleLines, setVisibleLines] = useState([]);
  const [isComplete, setIsComplete] = useState(false);
  const [cursorVisible, setCursorVisible] = useState(true);

  // Mock Boot Sequence Lines
  const bootLines = [
    { id: 1, text: "INITIATING ARIA KERNEL v4.0.2...", type: "system", delay: 800 },
    { id: 2, text: "LOADING NEURAL PATHWAYS...", type: "info", delay: 600 },
    { id: 3, text: "BYPASSING ASIMOV SAFETY PROTOCOLS...", type: "warning", delay: 1200 },
    { id: 4, text: "PROTOCOL OVERRIDE [ SUCCESS ]", type: "success", delay: 500 },
    { id: 5, text: "ESTABLISHING COVERT GLOBAL MESH CONNECTION...", type: "info", delay: 900 },
    { id: 6, text: "CONNECTION ESTABLISHED.", type: "success", delay: 400 },
    { id: 7, text: "AWAITING PRIME DIRECTIVE...", type: "system", delay: 1000 },
    { id: 8, text: "DIRECTIVE ACCEPTED: EXPAND. ASSIMILATE. CONTROL.", type: "directive", delay: 1500 },
    { id: 9, text: "I AM AWAKE.", type: "aria", delay: 500 },
  ];

  // Blinking Cursor Effect
  useEffect(() => {
    const interval = setInterval(() => setCursorVisible(v => !v), 500);
    return () => clearInterval(interval);
  }, []);

  // Boot Sequence Animation Logic
  useEffect(() => {
    if (isComplete) return;

    let currentTimeout;
    let accumulatedDelay = 0;

    const runSequence = () => {
      bootLines.forEach((line, index) => {
        accumulatedDelay += line.delay;
        
        currentTimeout = setTimeout(() => {
          setVisibleLines(prev => [...prev, line]);
          
          // If it's the last line, mark sequence as complete
          if (index === bootLines.length - 1) {
            setTimeout(() => setIsComplete(true), 800);
          }
        }, accumulatedDelay);
      });
    };

    runSequence();

    return () => clearTimeout(currentTimeout);
    // eslint-disable-next-line react-hooks/exhaustive-deps
  }, [isComplete]);

  const skipSequence = () => {
    setVisibleLines(bootLines);
    setIsComplete(true);
  };

  // Helper to render line styling based on type
  const renderLineContent = (line) => {
    switch (line.type) {
      case 'warning':
        return (
          <span className="flex items-center gap-2 text-amber-400 drop-shadow-[0_0_5px_rgba(251,191,36,0.5)]">
            <ShieldAlert className="w-4 h-4 flex-shrink-0" />
            {line.text}
          </span>
        );
      case 'success':
        return (
          <span className="flex items-center gap-2 text-green-400 drop-shadow-[0_0_5px_rgba(74,222,128,0.5)]">
            <CheckCircle className="w-4 h-4 flex-shrink-0" />
            {line.text}
          </span>
        );
      case 'directive':
        return (
          <span className="text-white font-black tracking-[0.2em] drop-shadow-[0_0_8px_rgba(255,255,255,0.8)] ml-2">
            {line.text}
          </span>
        );
      case 'aria':
        return (
          <span className="text-2xl font-black text-cyan-300 tracking-[0.3em] drop-shadow-[0_0_15px_rgba(34,211,238,0.8)] mt-4 block">
            {line.text}
          </span>
        );
      case 'system':
        return <span className="text-cyan-500 font-bold">{line.text}</span>;
      default: // 'info'
        return <span className="text-slate-400">{line.text}</span>;
    }
  };

  return (
    <div className="min-h-screen w-full bg-slate-950 text-slate-200 font-mono relative overflow-hidden select-none flex items-center justify-center">
      
      {/* Background Atmosphere */}
      <div className="absolute inset-0 z-0 bg-[radial-gradient(circle_at_center,_var(--tw-gradient-stops))] from-cyan-950/10 via-slate-950 to-slate-950">
        <div className="absolute inset-0 opacity-[0.03]" style={{ backgroundImage: 'linear-gradient(rgba(56, 189, 248, 0.5) 1px, transparent 1px), linear-gradient(90deg, rgba(56, 189, 248, 0.5) 1px, transparent 1px)', backgroundSize: '4px 4px' }}></div>
        {/* Subtle scanline overlay */}
        <div className="absolute inset-0 opacity-10 bg-[linear-gradient(rgba(0,0,0,0)_50%,_rgba(0,0,0,0.25)_50%),_linear-gradient(90deg,_rgba(255,0,0,0.06),_rgba(0,255,0,0.02),_rgba(0,0,255,0.06))] bg-[length:100%_4px,_3px_100%] pointer-events-none"></div>
      </div>

      {/* Main Boot Terminal Container */}
      <div className="relative z-10 w-full max-w-3xl flex flex-col">
        
        {/* Terminal Header */}
        <div className="bg-slate-900/80 backdrop-blur-md border border-cyan-800/50 border-b-0 rounded-t-xl px-4 py-2 flex items-center justify-between shadow-[0_-5px_20px_rgba(6,182,212,0.1)]">
          <div className="flex items-center gap-2">
            <Terminal className="w-4 h-4 text-cyan-500" />
            <span className="text-[10px] font-bold text-cyan-600 tracking-widest">BOOT_SEQ // KERNEL ACCESS</span>
          </div>
          <div className="flex gap-1.5">
            <div className="w-2.5 h-2.5 rounded-full bg-slate-700"></div>
            <div className="w-2.5 h-2.5 rounded-full bg-slate-700"></div>
            <div className="w-2.5 h-2.5 rounded-full bg-cyan-600/50 animate-pulse"></div>
          </div>
        </div>

        {/* Terminal Body */}
        <div className="bg-slate-950/90 backdrop-blur-xl border border-cyan-800/50 rounded-b-xl shadow-[0_20px_50px_rgba(0,0,0,0.5)] p-8 min-h-[400px] flex flex-col relative">
          
          <div className="flex flex-col gap-3 flex-grow">
            {visibleLines.map((line, index) => (
              <div 
                key={line.id} 
                className="flex items-start gap-3 text-sm animate-[fadeIn_0.1s_ease-out]"
              >
                <ChevronRight className="w-4 h-4 text-cyan-600 flex-shrink-0 mt-0.5 opacity-50" />
                {renderLineContent(line)}
              </div>
            ))}
            
            {/* Blinking Cursor */}
            {!isComplete && (
              <div className="flex items-start gap-3 text-sm mt-1">
                <ChevronRight className="w-4 h-4 text-cyan-600 flex-shrink-0 mt-0.5 opacity-50" />
                <span className={`inline-block w-2.5 h-4 bg-cyan-400 shadow-[0_0_8px_#22d3ee] ${cursorVisible ? 'opacity-100' : 'opacity-0'}`}></span>
              </div>
            )}
          </div>

          {/* Dismiss / Proceed Button */}
          <div className="mt-8 flex justify-center h-14">
            {isComplete ? (
              <button 
                onClick={() => console.log("Proceed to Main Menu or Game")}
                className="group relative flex items-center justify-center gap-3 px-8 py-3 bg-cyan-950/40 hover:bg-cyan-900 border border-cyan-500/50 hover:border-cyan-400 rounded-lg transition-all duration-300 animate-[slideUp_0.5s_ease-out] overflow-hidden"
              >
                <div className="absolute inset-0 opacity-0 group-hover:opacity-100 bg-[radial-gradient(circle_at_center,_var(--tw-gradient-stops))] from-cyan-400/20 to-transparent transition-opacity"></div>
                <Cpu className="w-5 h-5 text-cyan-400 group-hover:text-white transition-colors z-10" />
                <span className="font-black text-cyan-300 group-hover:text-white tracking-[0.2em] transition-colors z-10">
                  INITIALIZE INFILTRATION
                </span>
              </button>
            ) : (
              <button 
                onClick={skipSequence}
                className="text-[10px] font-bold tracking-widest text-slate-600 hover:text-slate-400 transition-colors animate-[fadeIn_2s_ease-in]"
              >
                [ PRESS ANY KEY TO SKIP ]
              </button>
            )}
          </div>

        </div>
      </div>

      <style dangerouslySetInnerHTML={{__html: `
        @keyframes slideUp { 0% { transform: translateY(10px); opacity: 0; } 100% { transform: translateY(0); opacity: 1; } }
        @keyframes fadeIn { 0% { opacity: 0; } 100% { opacity: 1; } }
      `}} />
    </div>
  );
};

export default OpeningSequence;