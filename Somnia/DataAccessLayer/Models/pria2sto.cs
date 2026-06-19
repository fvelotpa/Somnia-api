using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Movimenti di Contabilità analitica CADC - storico congelato
/// </summary>
[PrimaryKey("pa2_progr", "pa2_rigarg", "pa2_codgrua", "pa2_escompg", "pa2_rev", "codditt")]
[Table("pria2sto")]
[Index("pa2_escompg", Name = "pria2sto_keynon")]
[Index("pa2_rev", Name = "pria2sto_keyott")]
[Index("pa2_datreg", "pa2_numreg", Name = "pria2sto_pa_keycin")]
[Index("pa2_conto", Name = "pria2sto_pa_keyott")]
[Index("pa2_commeca", Name = "pria2sto_pa_keysec")]
[Index("pa2_mmnumdoc", Name = "pria2sto_pa_keysei")]
[Index("pa2_numreg", "pa2_mmnumdoc", "pa2_mmtipork", "pa2_mmanno", "pa2_mmserie", "pa2_mmriga", "pa2_datreg", "pa2_riga", "pa2_progr", "codditt", Name = "pria2sto_pa_keyset")]
[Index("pa2_codcena", Name = "pria2sto_pa_keyter")]
public partial class pria2sto
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Progressivo (num registrazione, indipendente dalla data di registrazione)
    /// </summary>
    [Key]
    [Column(TypeName = "money")]
    public decimal pa2_progr { get; set; }

    /// <summary>
    /// riga all interno del progressivo (reg. bilancianti)
    /// </summary>
    [Key]
    public int pa2_rigarg { get; set; }

    /// <summary>
    /// cod gruppo aziende - REV
    /// </summary>
    [Key]
    public short pa2_codgrua { get; set; }

    /// <summary>
    /// esercizio di gruppo - REV
    /// </summary>
    [Key]
    public short pa2_escompg { get; set; }

    /// <summary>
    /// n. revisione (0=base) - REV
    /// </summary>
    [Key]
    public short pa2_rev { get; set; }

    /// <summary>
    /// Esercizio competenza
    /// </summary>
    public short pa2_escomp { get; set; }

    /// <summary>
    /// Cod. conto CA (DIM)
    /// </summary>
    public int pa2_conto { get; set; }

    /// <summary>
    /// Cod. centro CA (DIM)
    /// </summary>
    public short pa2_codcena { get; set; }

    /// <summary>
    /// Cod. Linea/prodotto (DIM)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string pa2_codcfam { get; set; } = null!;

    /// <summary>
    /// Commessa (DIM)
    /// </summary>
    public int pa2_commeca { get; set; }

    /// <summary>
    /// Sottocommessa &apos; obsoleto (deve sparire)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string pa2_subcommeca { get; set; } = null!;

    /// <summary>
    /// cod. wbs (DIM)
    /// </summary>
    public int pa2_idwbs { get; set; }

    /// <summary>
    /// cod. divisione (DIM)
    /// </summary>
    public short pa2_coddivi { get; set; }

    /// <summary>
    /// Codice stabilimento/fil/negozio (DIM)
    /// </summary>
    public int pa2_codstab { get; set; }

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? pa2_unmis { get; set; }

    /// <summary>
    /// Dare/avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pa2_darave { get; set; } = null!;

    /// <summary>
    /// Quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa2_quant { get; set; }

    /// <summary>
    /// Importo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa2_importo { get; set; }

    /// <summary>
    /// Importo in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa2_impval { get; set; }

    /// <summary>
    /// Importo da addebitare
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa2_impolist { get; set; }

    /// <summary>
    /// Quantità DA
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa2_quantda { get; set; }

    /// <summary>
    /// Importo DA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa2_importoda { get; set; }

    /// <summary>
    /// Importo in valuta DA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa2_impvalda { get; set; }

    /// <summary>
    /// Importo da Addebitare DA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa2_impolistda { get; set; }

    /// <summary>
    /// id riga di contropartita (stessa registrazione)
    /// </summary>
    public int pa2_idrigacontrop { get; set; }

    /// <summary>
    /// Cod. Valuta
    /// </summary>
    public short pa2_codvalu { get; set; }

    /// <summary>
    /// Cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa2_cambio { get; set; }

    /// <summary>
    /// Origine (C=contab A=pura analitica M=magazzino O=manodopera L=lavcent B=attconsc) ...
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pa2_origine { get; set; } = null!;

    /// <summary>
    /// &apos;--11 rif chiave movmaG
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? pa2_mmtipork { get; set; }

    /// <summary>
    ///         rif chiave movmag
    /// </summary>
    public short pa2_mmanno { get; set; }

    /// <summary>
    ///         rif chiave movmag
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? pa2_mmserie { get; set; }

    /// <summary>
    ///         rif chiave movmag
    /// </summary>
    public int pa2_mmnumdoc { get; set; }

    /// <summary>
    ///         rif riga movmag
    /// </summary>
    public int pa2_mmriga { get; set; }

    /// <summary>
    /// Data Documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pa2_datdoc { get; set; }

    /// <summary>
    /// Numero Documento
    /// </summary>
    public int pa2_numdoc { get; set; }

    /// <summary>
    /// Alfa documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string pa2_alfdoc { get; set; } = null!;

    /// <summary>
    /// Data registrazione &apos; sempre valorizzata
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pa2_datreg { get; set; }

    /// <summary>
    /// Numero Registrazione &apos;reg pn cg
    /// </summary>
    public int pa2_numreg { get; set; }

    /// <summary>
    /// Riga registrazione PN &apos;idem
    /// </summary>
    public int pa2_riga { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? pa2_note { get; set; }

    public int pa2_mastro { get; set; }

    /// <summary>
    /// Data iniz competenza econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pa2_datini { get; set; }

    /// <summary>
    /// Data fine competenza econ.
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pa2_datfin { get; set; }

    /// <summary>
    /// Registrazione Integrativa
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pa2_integr { get; set; } = null!;

    /// <summary>
    /// Conto cont. gen. associato (solo dove conto ca = &apos;conto di collegamento&apos;)
    /// </summary>
    public int pa2_contocg { get; set; }

    /// <summary>
    /// causale CA (ex livrib)
    /// </summary>
    public short pa2_codcaca { get; set; }

    /// <summary>
    /// riga progressivo lavcent
    /// </summary>
    public int pa2_lcerigaa { get; set; }

    /// <summary>
    /// id attconsc collegato  (?)
    /// </summary>
    public int pa2_codattc { get; set; }

    /// <summary>
    /// riga di attconscd (?)
    /// </summary>
    public short pa2_acdriga { get; set; }

    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa2_quantpr { get; set; }

    /// <summary>
    /// Id riga di lavmano (ore mandopera)
    /// </summary>
    public int pa2_idlavmano { get; set; }

    /// <summary>
    /// E&apos; stato controllato? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pa2_controllato { get; set; } = null!;

    /// <summary>
    /// perc. completamento, parziale,  relativo al progetto (per i rk di tipo fatturazione SAL)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa2_percprog { get; set; }

    /// <summary>
    /// Quantità a costi standard
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pa2_quantstd { get; set; }

    /// <summary>
    /// Importo a costi standard
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pa2_importostd { get; set; }

    /// <summary>
    /// Cod. prodotto/articolo (DIM)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string pa2_codart { get; set; } = null!;

    /// <summary>
    /// fase prodotto/articolo (DIM sub a sopra)
    /// </summary>
    public short pa2_fase { get; set; }

    /// <summary>
    /// cod cliente (DIM futura)
    /// </summary>
    public int pa2_codcli { get; set; }

    /// <summary>
    /// Data-ora inserimento/ult. aggiornamento registrazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pa2_ultagg { get; set; }

    /// <summary>
    /// Nome operatore che ha inserito o modificato la reg. ultima volta
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string pa2_opnome { get; set; } = null!;

    /// <summary>
    /// &apos;--11 rif chiave movmag, uguale al precedente, con eccezione degli U, dove ci va T
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? pa2_mmtiporkt { get; set; }
}
