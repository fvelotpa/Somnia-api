using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Importi Provvigioni
/// </summary>
[PrimaryKey("pv_progr", "codditt")]
[Table("provvig")]
[Index("pv_numpart", Name = "provvig_keycin")]
[Index("pv_numdoc", Name = "provvig_keyqua")]
[Index("pv_codage", Name = "provvig_keysec")]
[Index("pv_conto", Name = "provvig_keyter")]
public partial class provvig
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Cod. agente  K
    /// </summary>
    public short pv_codage { get; set; }

    /// <summary>
    /// Tipo documento K
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pv_tipdoc { get; set; } = null!;

    /// <summary>
    /// Anno documento K
    /// </summary>
    public short pv_anno { get; set; }

    /// <summary>
    /// Serie documento K
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string pv_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento K
    /// </summary>
    public int pv_numdoc { get; set; }

    /// <summary>
    /// Numero rata K
    /// </summary>
    public short pv_numrat { get; set; }

    /// <summary>
    /// Data fattura
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime pv_datdoc { get; set; }

    /// <summary>
    /// Data fattura o data maturazione/scadenza (in base al tipo di Provv.)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pv_datscad { get; set; }

    /// <summary>
    /// Codice cliente
    /// </summary>
    public int pv_conto { get; set; }

    /// <summary>
    /// Anno partita
    /// </summary>
    public short pv_annpart { get; set; }

    /// <summary>
    /// Alfa del numero partita
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string pv_alfpart { get; set; } = null!;

    /// <summary>
    /// Numero partita
    /// </summary>
    public int pv_numpart { get; set; }

    /// <summary>
    /// Totale fattura
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pv_totfatt { get; set; }

    /// <summary>
    /// Imponibile provvigioni
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pv_impopv { get; set; }

    /// <summary>
    /// Importo provvigione della rata o fattura
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pv_provv { get; set; }

    /// <summary>
    /// Importo provv. maturata (vedi datmat)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pv_impvmat { get; set; }

    /// <summary>
    /// Importo Provv. pagate all&apos;agente (vedi datcorr)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pv_impvpag { get; set; }

    /// <summary>
    /// Cod. Pagamento
    /// </summary>
    public short pv_codpaga { get; set; }

    /// <summary>
    /// Tipo pagamento
    /// </summary>
    public short pv_tippaga { get; set; }

    /// <summary>
    /// S se chiusa (pagata in toto) la provvigione relativa, N se ancora aperta... I=sosp. per ins.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pv_flag { get; set; } = null!;

    /// <summary>
    /// (K) Origine del record M=da documenti. C=integr+,  A=acconto provv. S=star del credere/storno - ,  B=storno acconto. &apos;NET 2012:  T=da scaden X=simulazioni +/- , T = come M ca record su incassato nuovo sistema, Z = righe T che rielaborate non hanno scaden
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pv_origine { get; set; } = null!;

    /// <summary>
    /// Tipo tass. I=Italia, E=UE, X=extra-UE (non usato)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pv_tipotass { get; set; } = null!;

    /// <summary>
    /// Totale fattura in valuta (non usato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pv_vtotfatt { get; set; }

    /// <summary>
    /// Imponibile provvigioni in valuta (non usato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pv_vimpopv { get; set; }

    /// <summary>
    /// Importo provvigione della rata o fattura in valuta (non usato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pv_vprovv { get; set; }

    /// <summary>
    /// Importo provv. maturata in valuta (non usato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pv_vimpvmat { get; set; }

    /// <summary>
    /// Importo Provv. pagate all&apos;agente in valuta (non usato)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pv_vimpvpag { get; set; }

    /// <summary>
    /// Cambio (non usato)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal pv_cambio { get; set; }

    /// <summary>
    /// Valuta (non usato)
    /// </summary>
    public short pv_codvalu { get; set; }

    /// <summary>
    /// Totale omaggi e/o parte RB in pagamenti misti
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pv_totomag { get; set; }

    /// <summary>
    /// Totale omaggi in valuta e/o parte RB in pagamenti misti (non usato) &apos; fin qui net 2011
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pv_totomagv { get; set; }

    /// <summary>
    /// id contatore del rk provvig
    /// </summary>
    [Key]
    public int pv_progr { get; set; }

    /// <summary>
    /// segno valori : +1 , - 1 , 0 (0 solo insoluti, -1 per &apos;S&apos; e &apos;B&apos; e &apos;Y&apos;  come origine, gli altri dipende )
    /// </summary>
    public short pv_segno { get; set; }

    /// <summary>
    /// Data maturazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pv_datmatu { get; set; }

    /// <summary>
    /// Data corresponsione/liquidazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pv_datcorr { get; set; }

    /// <summary>
    /// da scaden : saldato S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string pv_scflsaldato { get; set; } = null!;

    /// <summary>
    /// da scaden : data saldo  /incasso
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pv_dtsaldato { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? pv_note { get; set; }

    /// <summary>
    /// Data scadenza effettiva: inizialmente uguale a pv_datscad, poi corretta in elaborazione maturato se una scadenza tipo RB viene raggruppata con data scadenza diversa
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? pv_datscadeff { get; set; }

    /// <summary>
    /// provvigioni nuovo incassato: memorizzo scaden.sc_importo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal pv_impscad { get; set; }
}
