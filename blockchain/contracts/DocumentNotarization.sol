pragma solidity ^0.8.0;

contract DocumentNotarization {
    event DocumentNotarized(
        bytes32 indexed documentHash,
        address indexed notary,
        uint256 timestamp,
        uint256 expirationTime
    );

    event NotarizationRevoked(
        bytes32 indexed documentHash,
        address indexed notary,
        uint256 timestamp
    );

    struct NotarizedDocument {
        address notary; 
        uint256 notarizationTime; 
        bool exists; 
        bool revoked; 
        uint256 expirationTime; 
    }

    mapping(bytes32 => NotarizedDocument) public documents;
    bytes32[] private documentHashes;
    uint256 private totalDocuments;

    function notarizeDocument(bytes32 documentHash, uint256 expirationDuration) external {
        require(!documents[documentHash].exists, "Document is already notarized.");

        uint256 expirationTime = block.timestamp + expirationDuration;

        documents[documentHash] = NotarizedDocument({
            notary: msg.sender,
            notarizationTime: block.timestamp,
            exists: true,
            revoked: false,
            expirationTime: expirationTime
        });

        addDocumentHash(documentHash);
        emit DocumentNotarized(documentHash, msg.sender, block.timestamp, expirationTime);
    }

    function revokeNotarization(bytes32 documentHash) external {
        NotarizedDocument storage doc = documents[documentHash];
        require(doc.exists, "Document is not notarized.");
        require(msg.sender == doc.notary, "Only the notary can revoke this notarization.");
        require(!doc.revoked, "Notarization has already been revoked.");

        doc.revoked = true;
        emit NotarizationRevoked(documentHash, msg.sender, block.timestamp);
    }

    function isDocumentNotarized(bytes32 documentHash) external view returns (bool) {
        NotarizedDocument storage doc = documents[documentHash];
        return doc.exists && !doc.revoked && !isDocumentExpired(documentHash);
    }

    function isDocumentExpired(bytes32 documentHash) public view returns (bool) {
        NotarizedDocument storage doc = documents[documentHash];
        return doc.exists && !doc.revoked && block.timestamp > doc.expirationTime;
    }

    function searchDocumentsByNotary(address notary) external view returns (bytes32[] memory) {
        uint256 count = 0;

        for (uint256 i = 0; i < totalDocuments; i++) {
            bytes32 docHash = documentHashes[i];
            if (documents[docHash].notary == notary && !documents[docHash].revoked && !isDocumentExpired(docHash)) {
                count++;
            }
        }

        bytes32[] memory foundDocuments = new bytes32[](count);
        uint256 index = 0;

        for (uint256 i = 0; i < totalDocuments; i++) {
            bytes32 docHash = documentHashes[i];
            if (documents[docHash].notary == notary && !documents[docHash].revoked && !isDocumentExpired(docHash)) {
                foundDocuments[index] = docHash;
                index++;
            }
        }

        return foundDocuments;
    }

    function addDocumentHash(bytes32 documentHash) internal {
        documentHashes.push(documentHash);
        totalDocuments++;
    }
}