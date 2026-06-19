using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Dettaglio budget
/// </summary>
[PrimaryKey("bu2_progr", "bu2_rigarg", "codditt")]
[Table("cabudgetd")]
[Index("bu2_escomp", Name = "cabudgetd_bu_escomp")]
[Index("bu2_mese", Name = "cabudgetd_bu_mese")]
[Index("bu2_conto", Name = "cabudgetd_pa_keyott")]
[Index("bu2_commeca", Name = "cabudgetd_pa_keysec")]
[Index("bu2_codcena", Name = "cabudgetd_pa_keyter")]
public partial class cabudgetd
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
    public decimal bu2_progr { get; set; }

    /// <summary>
    /// riga all interno del progressivo (reg. bilancianti)
    /// </summary>
    [Key]
    public int bu2_rigarg { get; set; }

    /// <summary>
    /// cod gruppo aziende
    /// </summary>
    public short bu2_codgrua { get; set; }

    /// <summary>
    /// Tipo Budget ecc. (altre prevedere...) D=divisione, S=stab-fil  K=cliente A=articolo X =altro Y=azienda Z=cod. aggregaz. budget
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bu2_tipork { get; set; } = null!;

    /// <summary>
    /// Cod. aggregaz. budget (tabdica)
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string bu2_coddica { get; set; } = null!;

    /// <summary>
    /// tipologia di centro di costo (come in testata)
    /// </summary>
    public short bu2_codtcdc { get; set; }

    /// <summary>
    /// esercizio di gruppo
    /// </summary>
    public short bu2_escompg { get; set; }

    /// <summary>
    /// n. revisione (0=base)
    /// </summary>
    public short bu2_rev { get; set; }

    /// <summary>
    /// Riga (anche ins. tra una riga e l&apos;altra...) (di caschebud) fin qui K di schebud
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bu2_riga { get; set; }

    /// <summary>
    /// Esercizio
    /// </summary>
    public short bu2_escomp { get; set; }

    /// <summary>
    /// anno defin del budget
    /// </summary>
    public short bu2_anno { get; set; }

    /// <summary>
    /// mese di definiz. del budget (per il 1.o trimestre è 3)
    /// </summary>
    public short bu2_mese { get; set; }

    /// <summary>
    /// Cod. conto CA (DIM)
    /// </summary>
    public int bu2_conto { get; set; }

    /// <summary>
    /// Cod. centro CA (DIM)
    /// </summary>
    public short bu2_codcena { get; set; }

    /// <summary>
    /// Cod. Linea/prodotto (DIM)
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string bu2_codcfam { get; set; } = null!;

    /// <summary>
    /// Commessa (DIM)
    /// </summary>
    public int bu2_commeca { get; set; }

    /// <summary>
    /// Sottocommessa &apos; obsoleto (deve sparire)
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string bu2_subcommeca { get; set; } = null!;

    /// <summary>
    /// cod. wbs (DIM)
    /// </summary>
    public int bu2_idwbs { get; set; }

    /// <summary>
    /// cod. divisione (DIM)
    /// </summary>
    public short bu2_coddivi { get; set; }

    /// <summary>
    /// Codice stabilimento/fil/negozio (DIM)
    /// </summary>
    public int bu2_codstab { get; set; }

    /// <summary>
    /// Cod. prodotto/articolo (DIM)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string bu2_codart { get; set; } = null!;

    /// <summary>
    /// fase prodotto/articolo (DIM sub a sopra)
    /// </summary>
    public short bu2_fase { get; set; }

    /// <summary>
    /// cod cliente (DIM)
    /// </summary>
    public int bu2_codcli { get; set; }

    /// <summary>
    /// Voce aggregaz. budget (tabdicv) NON USATO
    /// </summary>
    [StringLength(12)]
    [Unicode(false)]
    public string bu2_coddicv { get; set; } = null!;

    /// <summary>
    /// Unità di misura
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? bu2_unmis { get; set; }

    /// <summary>
    /// Dare/avere
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bu2_darave { get; set; } = null!;

    /// <summary>
    /// Quantità
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bu2_quant { get; set; }

    /// <summary>
    /// Importo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bu2_importo { get; set; }

    /// <summary>
    /// Quantità DA
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bu2_quantda { get; set; }

    /// <summary>
    /// Importo DA
    /// </summary>
    [Column(TypeName = "money")]
    public decimal bu2_importoda { get; set; }

    /// <summary>
    /// id riga di contropartita (stessa registrazione)
    /// </summary>
    public int bu2_idrigacontrop { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? bu2_note { get; set; }

    /// <summary>
    /// Conto cont. gen. associato (solo dove conto ca = &apos;conto di collegamento&apos;)
    /// </summary>
    public int bu2_contocg { get; set; }

    /// <summary>
    /// causale CA (ex livrib)
    /// </summary>
    public short bu2_codcaca { get; set; }

    /// <summary>
    /// E&apos; stato controllato? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bu2_controllato { get; set; } = null!;

    /// <summary>
    /// Data-ora inserimento/ult. aggiornamento registrazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime bu2_ultagg { get; set; }

    /// <summary>
    /// Nome operatore che ha inserito o modificato la reg. ultima volta
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string bu2_opnome { get; set; } = null!;
}
