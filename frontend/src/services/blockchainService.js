import { BrowserProvider, Contract, isAddress, keccak256 } from "ethers";
import { ethers } from "ethers";

const ganacheNetworks = {
  ganache1: {
    chainId: "0x539",
    chainName: "Ethereum test",
    rpcUrl: "http://127.0.0.1:7545",
    contractAddress: "0x5fbdb2315678afecb367f032d93f642f64180aa3",
    nativeCurrency: { name: "Ether", symbol: "ETH", decimals: 18 },
  },
  ganache2: {
    chainId: "0x562",
    chainName: "Polygontest", 
    rpcUrl: "http://127.0.0.1:8546",
    contractAddress: "0x5fbdb2315678afecb367f032d93f642f64180aa3",
    nativeCurrency: { name: "Matic", symbol: "MATIC", decimals: 18 },
  },
  ganache3: {
    chainId: "0x15e0",
    chainName: "Binancetest",
    rpcUrl: "http://127.0.0.1:8547", 
    contractAddress: "0x5fbdb2315678afecb367f032d93f642f64180aa3",
    nativeCurrency: { name: "Binance Coin", symbol: "BNB", decimals: 18 },
  },
};

let currentNetworkKey = "ganache1";

export const setCurrentNetwork = (networkKey) => {
  if (!ganacheNetworks[networkKey]) {
    throw new Error(`Network key ${networkKey} is not configured`);
  }
  currentNetworkKey = networkKey;
};

export const getCurrentNetwork = () => ganacheNetworks[currentNetworkKey];

export const checkAndSwitchNetwork = async (networkKey = currentNetworkKey) => {
  if (typeof window.ethereum === "undefined") {
    throw new Error("MetaMask is not installed");
  }

  const network = ganacheNetworks[networkKey];
  const chainId = await window.ethereum.request({ method: "eth_chainId" });
  
  if (parseInt(chainId, 16) !== parseInt(network.chainId, 16)) {
    try {
      await window.ethereum.request({
        method: "wallet_switchEthereumChain",
        params: [{ chainId: network.chainId }],
      });
    } catch (switchError) {
      if (switchError.code === 4902) {
        await window.ethereum.request({
          method: "wallet_addEthereumChain",
          params: [{
            chainId: network.chainId,
            chainName: network.chainName,
            nativeCurrency: network.nativeCurrency,
            rpcUrls: [network.rpcUrl],
          }],
        });
      }
    }
  }
};

export const getBlockchainData = async (networkKey = currentNetworkKey) => {
  if (typeof window.ethereum === "undefined") {
    throw new Error("MetaMask is not installed");
  }

  const accounts = await window.ethereum.request({ method: "eth_requestAccounts" });
  const provider = new ethers.BrowserProvider(window.ethereum);
  const signer = await provider.getSigner();
  
  // Note: Contract ABI would need to be imported or defined here
  // const contract = new ethers.Contract(ganacheNetworks[networkKey].contractAddress, contractABI, signer);
  
  return { provider, signer };
};

export const hashDocument = (file) => {
  return new Promise((resolve, reject) => {
    const reader = new FileReader();
    reader.onload = () => {
      const hash = keccak256(new Uint8Array(reader.result));
      resolve(hash);
    };
    reader.onerror = reject;
    reader.readAsArrayBuffer(file);
  });
};

export const getCurrentAccount = async () => {
  const { signer } = await getBlockchainData();
  return await signer.getAddress();
};