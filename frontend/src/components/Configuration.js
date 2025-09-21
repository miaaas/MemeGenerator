import React from 'react';

const Configuration = ({ 
  config, 
  onConfigChange, 
  onWatermarkUpload,
  savedConfigs,
  selectedConfigId,
  onSaveConfig,
  onLoadConfig,
  fontFamilies,
  textAlignOptions,
  watermarkPositions
}) => {

  return (
    <div className="card">
      <h2>⚙️ Configuration</h2>
      
      <div className="form-group">
        <label>Top Text</label>
        <textarea
          value={config.topText}
          onChange={(e) => onConfigChange('topText', e.target.value)}
          placeholder="Enter top text..."
          rows="2"
        />
      </div>

      <div className="form-group">
        <label>Bottom Text</label>
        <textarea
          value={config.bottomText}
          onChange={(e) => onConfigChange('bottomText', e.target.value)}
          placeholder="Enter bottom text..."
          rows="2"
        />
      </div>

      <div className="form-group">
        <label>Font Family</label>
        <select
          value={config.fontFamily}
          onChange={(e) => onConfigChange('fontFamily', e.target.value)}
        >
          {fontFamilies.map(font => (
            <option key={font} value={font}>{font}</option>
          ))}
        </select>
      </div>

      <div className="form-group">
        <label>Font Size: {config.fontSize}px</label>
        <div className="range-group">
          <input
            type="range"
            min="12"
            max="120"
            value={config.fontSize}
            onChange={(e) => onConfigChange('fontSize', parseInt(e.target.value))}
          />
          <span className="range-value">{config.fontSize}px</span>
        </div>
      </div>

      <div className="form-group">
        <label>Text Color</label>
        <input
          type="color"
          value={config.textColor}
          onChange={(e) => onConfigChange('textColor', e.target.value)}
        />
      </div>

      <div className="form-group">
        <label>Stroke Color</label>
        <input
          type="color"
          value={config.strokeColor}
          onChange={(e) => onConfigChange('strokeColor', e.target.value)}
        />
      </div>

      <div className="form-group">
        <label>Stroke Width: {config.strokeWidth}px</label>
        <div className="range-group">
          <input
            type="range"
            min="0"
            max="10"
            value={config.strokeWidth}
            onChange={(e) => onConfigChange('strokeWidth', parseInt(e.target.value))}
          />
          <span className="range-value">{config.strokeWidth}px</span>
        </div>
      </div>

      <div className="form-group">
        <label>Text Align</label>
        <select
          value={config.textAlign}
          onChange={(e) => onConfigChange('textAlign', e.target.value)}
        >
          {textAlignOptions.map(option => (
            <option key={option.value} value={option.value}>
              {option.label}
            </option>
          ))}
        </select>
      </div>

      <div className="form-group">
        <label>Padding: {config.padding}px</label>
        <div className="range-group">
          <input
            type="range"
            min="0"
            max="100"
            value={config.padding}
            onChange={(e) => onConfigChange('padding', parseInt(e.target.value))}
          />
          <span className="range-value">{config.padding}px</span>
        </div>
      </div>

      <div className="form-group">
        <div className="checkbox-group">
          <input
            type="checkbox"
            checked={config.allCaps}
            onChange={(e) => onConfigChange('allCaps', e.target.checked)}
          />
          <label>ALL CAPS</label>
        </div>
      </div>

      <div className="form-group">
        <label>Preview Scale</label>
        <div className="range-group">
          <input
            type="range"
            min="0.05"
            max="0.25"
            step="0.01"
            value={config.scaleDown}
            onChange={(e) => onConfigChange('scaleDown', parseFloat(e.target.value))}
          />
          <span className="range-value">{Math.round(config.scaleDown * 100)}%</span>
        </div>
        <small>Adjust preview image size (5% - 25%)</small>
      </div>

      <div className="watermark-section">
        <h4>🎨 Watermark (Optional)</h4>
        <div className="form-group">
          <label>Watermark Image</label>
          <input
            type="file"
            accept="image/png,image/jpeg"
            onChange={onWatermarkUpload}
          />
        </div>

        {config.watermarkImage && (
          <div className="form-group">
            <label>Watermark Position</label>
            <select
              value={config.watermarkPosition}
              onChange={(e) => onConfigChange('watermarkPosition', e.target.value)}
            >
              {watermarkPositions.map(position => (
                <option key={position} value={position}>
                  {position.replace('-', ' ').replace(/\b\w/g, l => l.toUpperCase())}
                </option>
              ))}
            </select>
          </div>
        )}
      </div>

      <div className="config-save">
        <h3>💾 Save Configuration</h3>
        <div className="config-save-buttons">
          <button className="button" onClick={onSaveConfig}>
            Save Current Config
          </button>
        </div>
        
        {savedConfigs.length > 0 && (
          <div style={{ marginTop: '15px' }}>
            <label>Load Saved Configuration:</label>
            <select
              value={selectedConfigId || ''}
              onChange={(e) => onLoadConfig(parseInt(e.target.value))}
              style={{ width: '100%', marginTop: '5px' }}
            >
              <option value="">Select a configuration...</option>
              {savedConfigs.map(config => (
                <option key={config.id} value={config.id}>
                  {config.topText} / {config.bottomText} ({new Date(config.updatedAt).toLocaleDateString()})
                </option>
              ))}
            </select>
          </div>
        )}
      </div>
    </div>
  );
};

export default Configuration;
