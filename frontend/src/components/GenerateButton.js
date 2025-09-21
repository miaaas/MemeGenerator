import React from 'react';

const GenerateButton = ({ onGenerate, loading, disabled }) => {
  return (
    <div className="card" style={{ textAlign: 'center' }}>
      <button 
        className="button" 
        onClick={onGenerate}
        disabled={disabled || loading}
        style={{ fontSize: '18px', padding: '20px 40px' }}
      >
        {loading ? 'Generating...' : '🎨 Generate Meme'}
      </button>
    </div>
  );
};

export default GenerateButton;
