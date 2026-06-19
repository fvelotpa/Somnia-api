using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe progetto
/// </summary>
[PrimaryKey("codditt", "ivm_anno", "ivm_serie", "ivm_idproj", "ivm_vers", "ivm_ivlid", "ivm_progr")]
[Table("imprevmov")]
[Index("codditt", "ivm_anno", "ivm_serie", "ivm_idproj", "ivm_vers", "ivm_progr", "ivm_id", "ivm_terzi", Name = "IMPREVMOV_Keysec")]
public partial class imprevmov
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short ivm_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string ivm_serie { get; set; } = null!;

    /// <summary>
    /// ID progetto
    /// </summary>
    [Key]
    public int ivm_idproj { get; set; }

    /// <summary>
    /// Versione
    /// </summary>
    [Key]
    public int ivm_vers { get; set; }

    /// <summary>
    /// Identificativo univoco del livello del progetto
    /// </summary>
    [Key]
    public int ivm_ivlid { get; set; }

    /// <summary>
    /// ID progressivo univoco per ditta
    /// </summary>
    [Key]
    public int ivm_progr { get; set; }

    /// <summary>
    /// ID riga univoco per progetto
    /// </summary>
    public int ivm_id { get; set; }

    /// <summary>
    /// Livello (1/2/3)
    /// </summary>
    public int ivm_ivllivello { get; set; }

    /// <summary>
    /// Ordinamento all&apos;interno del livello 0
    /// </summary>
    public int ivm_ivlordin { get; set; }

    /// <summary>
    /// Ordinamento all&apos;interno del livello 1
    /// </summary>
    public int ivm_ivlordin1 { get; set; }

    /// <summary>
    /// Ordinamento all&apos;interno del livello 2
    /// </summary>
    public int ivm_ivlordin2 { get; set; }

    /// <summary>
    /// Ordinamento all&apos;interno del livello 3
    /// </summary>
    public int ivm_ivlordin3 { get; set; }

    /// <summary>
    /// ID riga collegamento a ricavo
    /// </summary>
    public int ivm_idric { get; set; }

    /// <summary>
    /// Commessa
    /// </summary>
    public int ivm_commeca { get; set; }

    /// <summary>
    /// Status preventivo (N=bozza; E=emesso; S=aperta commessa/accettato; R=rifiutato; C=chiuso, fatturato tutto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_status { get; set; } = null!;

    /// <summary>
    /// ID impianto
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ivm_idimp { get; set; }

    /// <summary>
    /// Cod. articolo impianto
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ivm_codartimp { get; set; }

    /// <summary>
    /// ID sezione (RICAVI , fissa per i ricavi )
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string ivm_sez { get; set; } = null!;

    /// <summary>
    /// Ordinamento
    /// </summary>
    public int ivm_ordin { get; set; }

    /// <summary>
    /// Tipo riga (A=articolo, M=Manodopera, B=art libero, C=perc +/- gruppo, E=perc +/- progress,  D=descrittivo, T=titolo paragr, R=Ricavo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_tiporiga { get; set; } = null!;

    /// <summary>
    /// Indica se è un servizio in conto terzi (S=Si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_terzi { get; set; } = null!;

    /// <summary>
    /// Tipo flusso/approvigionmento articolo o servizio, solo per righe A e B (O=ordine, S=scarico da magazzino/stock)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_tipoappart { get; set; } = null!;

    /// <summary>
    /// Storno (S=si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_storno { get; set; } = null!;

    /// <summary>
    /// Solo per i ricavi , definisce il tipo di fattura (D=Definitiva, A=acconto, S=Sal)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_tipofatt { get; set; } = null!;

    /// <summary>
    /// Codice articolo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ivm_codart { get; set; }

    /// <summary>
    /// Codice matricola
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? ivm_matric { get; set; }

    /// <summary>
    /// Codice voce preventivo
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ivm_codivpr { get; set; }

    /// <summary>
    /// Descrizione riga preventivo
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? ivm_descr { get; set; }

    /// <summary>
    /// Stampa nel totale ricavi (S=Si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_constotric { get; set; } = null!;

    /// <summary>
    /// Stampa nel totale costi (S=Si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_constotcos { get; set; } = null!;

    /// <summary>
    /// Stampa nell&apos;offerta cliente (S=Si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_stampacli { get; set; } = null!;

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ivm_ump { get; set; }

    /// <summary>
    /// Quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_quant { get; set; }

    /// <summary>
    /// Prezzo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_prezzo { get; set; }

    /// <summary>
    /// Sconto
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_sconto { get; set; }

    /// <summary>
    /// Prezzo unitario costi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_costo { get; set; }

    /// <summary>
    /// Totale costo di riga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_costoriga { get; set; }

    /// <summary>
    /// Prezzo unitario costi consuntivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_costocons { get; set; }

    /// <summary>
    /// Classe di ricarico (da 1 a 5)
    /// </summary>
    public int ivm_clasric { get; set; }

    /// <summary>
    /// Percentuale di ricarico riga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_perrica { get; set; }

    /// <summary>
    /// Cod. Iva
    /// </summary>
    public int ivm_codiva { get; set; }

    /// <summary>
    /// Valore di riga
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_valore { get; set; }

    /// <summary>
    /// Codice articolo libero
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? ivm_codartforn { get; set; }

    /// <summary>
    /// Codice fornitore
    /// </summary>
    public int ivm_codforn { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? ivm_note { get; set; }

    /// <summary>
    /// ID alternativa (all&apos;interno della sezione)
    /// </summary>
    [StringLength(6)]
    [Unicode(false)]
    public string ivm_idalt { get; set; } = null!;

    /// <summary>
    /// Voce completata (S=Si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_vocechius { get; set; } = null!;

    /// <summary>
    /// Costo a finire
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_costoafin { get; set; }

    /// <summary>
    /// Voce fatturata (S=Si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_vocefatt { get; set; } = null!;

    /// <summary>
    /// Voce consuntivata (S=Si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_vocecons { get; set; } = null!;

    /// <summary>
    /// Acconto evaso (S=Si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_accevaso { get; set; } = null!;

    /// <summary>
    /// Voce con proposta d&apos;ordine generata (S=Si, N=No)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_voceord { get; set; } = null!;

    /// <summary>
    /// Quantità a consuntivo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_quantcons { get; set; }

    /// <summary>
    /// Tipo riga preventivo (C=a corpo, E=in economia)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_tipopr { get; set; } = null!;

    /// <summary>
    /// Quantità da fatturare
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_quantdafat { get; set; }

    /// <summary>
    /// Totale paragrafo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_totale { get; set; }

    /// <summary>
    /// Totale progressivo paragrafi
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_totprogr { get; set; }

    /// <summary>
    /// Totale manuale
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_totman { get; set; }

    /// <summary>
    /// percorso file da stampare (word)
    /// </summary>
    [StringLength(255)]
    public string? ivm_pathfile { get; set; }

    /// <summary>
    /// Tipo Documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ivm_mmtipork { get; set; }

    /// <summary>
    /// Anno Documento
    /// </summary>
    public int? ivm_mmanno { get; set; }

    /// <summary>
    /// Serie Documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ivm_mmserie { get; set; }

    /// <summary>
    /// Numero Documento
    /// </summary>
    public int? ivm_mmnumdoc { get; set; }

    /// <summary>
    /// Riga Documento
    /// </summary>
    public int? ivm_mmriga { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ivm_ultagg { get; set; }

    /// <summary>
    /// Data/ora ricavo programmato
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? ivm_datric { get; set; }

    /// <summary>
    /// Flag Kit (&apos; &apos;=Nessuno, A=Kit/DIBA Analitico, S=Kit/DIBA Sintetico, B=Comp. Kit/DIBA Analitico, T=Comp. Kit/DIBA Sintetico)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string ivm_flkit { get; set; } = null!;

    /// <summary>
    /// Rif. alla riga del padre-kit
    /// </summary>
    public int ivm_ktriga { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ivm_opnome { get; set; } = null!;

    /// <summary>
    /// Tipo Documento Cons.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ivm_mmtiporkc { get; set; }

    /// <summary>
    /// Anno Documento Cons.
    /// </summary>
    public int? ivm_mmannoc { get; set; }

    /// <summary>
    /// Serie Documento Cons.
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ivm_mmseriec { get; set; }

    /// <summary>
    /// Numero Documento Cons.
    /// </summary>
    public int? ivm_mmnumdocc { get; set; }

    /// <summary>
    /// Riga Documento Cons.
    /// </summary>
    public int? ivm_mmrigac { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? ivm_motipork { get; set; }

    /// <summary>
    /// Anno
    /// </summary>
    public short? ivm_moanno { get; set; }

    /// <summary>
    /// Serie numerazione documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? ivm_moserie { get; set; }

    /// <summary>
    /// Numero documento
    /// </summary>
    public int? ivm_monumord { get; set; }

    /// <summary>
    /// Riga
    /// </summary>
    public int? ivm_moriga { get; set; }

    /// <summary>
    /// Tempo di posa
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_tempoposa { get; set; }

    /// <summary>
    /// ID Riga manodopera
    /// </summary>
    public int ivm_idrigamanod { get; set; }

    /// <summary>
    /// Quantità fatturata
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_quantfatt { get; set; }

    /// <summary>
    /// Valore di riga fatturato
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_valorefatt { get; set; }

    /// <summary>
    /// Per qta prezzo
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal ivm_perqta { get; set; }
}
