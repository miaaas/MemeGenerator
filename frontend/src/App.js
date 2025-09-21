import React from 'react';
import './index.css';
import UploadArea from './components/UploadArea';
import Preview from './components/Preview';
import Configuration from './components/Configuration';
import GenerateButton from './components/GenerateButton';
import Message from './components/Message';
import { useMemeGenerator } from './hooks/useMemeGenerator';

function App() {
  const {
    // State
    image,
    previewImage,
    loading,
    error,
    success,
    config,
    savedConfigs,
    selectedConfigId,
    fileInputRef,
    
    // Constants
    fontFamilies,
    textAlignOptions,
    watermarkPositions,
    
    // Functions
    handleImageUpload,
    handleConfigChange,
    handleWatermarkUpload,
    generateMeme,
    saveConfiguration,
    loadConfiguration,
    clearMessages
  } = useMemeGenerator();

  return (
    <div className="App">
      <header className="App-header">
        <h1>🎭 Meme Creator</h1>
        <p>Create amazing memes with custom text, fonts, and watermarks!</p>
      </header>

      <Message 
        error={error} 
        success={success} 
        onClear={clearMessages} 
      />

      <div className="grid">
        <div className="left-panel">
          <UploadArea 
            onImageUpload={handleImageUpload}
            fileInputRef={fileInputRef}
          />
          
          <Preview 
            previewImage={previewImage}
            loading={loading}
            image={image}
          />
        </div>

        <div className="right-panel">
          <Configuration
            config={config}
            onConfigChange={handleConfigChange}
            onWatermarkUpload={handleWatermarkUpload}
            savedConfigs={savedConfigs}
            selectedConfigId={selectedConfigId}
            onSaveConfig={saveConfiguration}
            onLoadConfig={loadConfiguration}
            fontFamilies={fontFamilies}
            textAlignOptions={textAlignOptions}
            watermarkPositions={watermarkPositions}
          />
        </div>
      </div>

      <GenerateButton
        onGenerate={generateMeme}
        loading={loading}
        disabled={!image}
      />
    </div>
  );
}

export default App;