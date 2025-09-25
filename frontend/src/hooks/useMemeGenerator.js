import { useState, useRef, useEffect } from 'react';
import axios from 'axios';

const API_BASE_URL = '/api';

export const useMemeGenerator = () => {
  const [image, setImage] = useState(null);
  const [previewImage, setPreviewImage] = useState(null);
  const [loading, setLoading] = useState(false);
  const [error, setError] = useState('');
  const [success, setSuccess] = useState('');
  const [config, setConfig] = useState({
    topText: '',
    bottomText: '',
    fontFamily: 'Liberation Sans',
    fontSize: 48,
    textColor: '#FFFFFF',
    strokeColor: '#000000',
    strokeWidth: 4,
    textAlign: 'center',
    padding: 20,
    allCaps: true,
    watermarkImage: '',
    watermarkPosition: 'bottom-right',
    scaleDown: 0.05
  });
  const [savedConfigs, setSavedConfigs] = useState([]);
  const [selectedConfigId, setSelectedConfigId] = useState(null);
  const fileInputRef = useRef(null);

  const [fontFamilies, setFontFamilies] = useState([]);

  const textAlignOptions = [
    { value: 'center', label: 'Center' },
    { value: 'left', label: 'Left' },
    { value: 'right', label: 'Right' }
  ];

  const watermarkPositions = [
    'top-left', 'top-right', 'bottom-left', 'bottom-right'
  ];

  const generatePreview = async (imageData) => {
    if (!imageData) return;

    try {
      const response = await axios.post(`${API_BASE_URL}/meme/preview`, {
        imageData: imageData,
        topText: config.topText,
        bottomText: config.bottomText,
        fontFamily: config.fontFamily,
        fontSize: config.fontSize,
        textColor: config.textColor,
        strokeColor: config.strokeColor,
        strokeWidth: config.strokeWidth,
        textAlign: config.textAlign,
        padding: config.padding,
        allCaps: config.allCaps,
        watermarkImage: config.watermarkImage,
        watermarkPosition: config.watermarkPosition,
        scaleDown: config.scaleDown
      }, {
        responseType: 'blob'
      });
      
      const previewUrl = URL.createObjectURL(response.data);
      setPreviewImage(previewUrl);
    } catch (err) {
      setError('Error generating preview: ' + (err.message || 'Unknown error'));
    }
  };

  const generateMeme = async () => {
    if (!image) return;

    setLoading(true);
    setError('');

    try {
      const response = await axios.post(`${API_BASE_URL}/meme/generate`, {
        imageData: image,
        topText: config.topText,
        bottomText: config.bottomText,
        fontFamily: config.fontFamily,
        fontSize: config.fontSize,
        textColor: config.textColor,
        strokeColor: config.strokeColor,
        strokeWidth: config.strokeWidth,
        textAlign: config.textAlign,
        padding: config.padding,
        allCaps: config.allCaps,
        watermarkImage: config.watermarkImage,
        watermarkPosition: config.watermarkPosition
      }, {
        responseType: 'blob'
      });
      
      // Create download link
      const memeUrl = URL.createObjectURL(response.data);
      const link = document.createElement('a');
      link.download = 'meme.png';
      link.href = memeUrl;
      document.body.appendChild(link);
      link.click();
      document.body.removeChild(link);
      
      setSuccess('Meme generated and downloaded successfully!');
    } catch (err) {
      setError('Error generating meme: ' + (err.message || 'Unknown error'));
    } finally {
      setLoading(false);
    }
  };

  const saveConfiguration = async () => {
    try {
      let response;
      if (selectedConfigId) {
        // Update existing configuration
        response = await axios.put(`${API_BASE_URL}/config/${selectedConfigId}`, {
          ...config,
          id: selectedConfigId
        });
        // Update the config in the saved configs list
        setSavedConfigs(savedConfigs.map(c => c.id === selectedConfigId ? response.data : c));
        setSuccess('Configuration updated successfully!');
      } else {
        // Create new configuration
        response = await axios.post(`${API_BASE_URL}/config`, config);
        setSavedConfigs([...savedConfigs, response.data]);
        setSelectedConfigId(response.data.id); // Set the new config as selected
        setSuccess('Configuration saved successfully!');
      }
    } catch (err) {
      setError('Error saving configuration: ' + (err.response?.data?.message || err.message));
    }
  };

  const loadConfiguration = async (configId) => {
    try {
      const response = await axios.get(`${API_BASE_URL}/config/${configId}`);
      setConfig(response.data);
      setSelectedConfigId(configId);
      
      // Regenerate preview if image exists
      if (image) {
        generatePreview(image);
      }
      setSuccess('Configuration loaded successfully!');
    } catch (err) {
      setError('Error loading configuration: ' + (err.response?.data?.message || err.message));
    }
  };

  const loadSavedConfigs = async () => {
    try {
      const response = await axios.get(`${API_BASE_URL}/config`);
      setSavedConfigs(response.data);
    } catch (err) {
      setError('Error loading configurations: ' + (err.response?.data?.message || err.message));
    }
  };

  const loadAvailableFonts = async () => {
    try {
      const response = await axios.get(`${API_BASE_URL}/font/available`);
      setFontFamilies(response.data);
    } catch (err) {
      setError('Error loading fonts: ' + (err.response?.data?.message || err.message));
      setFontFamilies([]);
    }
  };


  const handleConfigChange = (field, value) => {
    const newConfig = { ...config, [field]: value };
    setConfig(newConfig);
  };

  const handleImageUpload = (file) => {
    if (!file) return;

    const reader = new FileReader();
    reader.onload = (e) => {
      setImage(e.target.result);
      generatePreview(e.target.result);
    };
    reader.readAsDataURL(file);
  };

  const handleWatermarkUpload = (event) => {
    const file = event.target.files[0];
    if (!file) return;

    const reader = new FileReader();
    reader.onload = (e) => {
      const base64 = e.target.result.split(',').Last();
      handleConfigChange('watermarkImage', base64);
    };
    reader.readAsDataURL(file);
  };

  const clearMessages = () => {
    setError('');
    setSuccess('');
  };

  // Load saved configs and fonts on mount
  useEffect(() => {
    loadSavedConfigs();
    loadAvailableFonts();
  }, []);

  // Auto-generate preview when config or image changes
  useEffect(() => {
    if (image) {
      const timeoutId = setTimeout(() => {
        generatePreview(image);
      }, 100); // 100ms delay for live preview
      
      return () => clearTimeout(timeoutId);
    }
  }, [config, image]);

  return {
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
  };
};
