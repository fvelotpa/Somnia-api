using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Picking e ric. merci  in corso
/// </summary>
[PrimaryKey("tp_idpick", "tp_rigapick", "codditt")]
[Table("testpic")]
[Index("codditt", "tp_mxtipork", "tp_mxanno", "tp_mxserie", "tp_mxnumdoc", Name = "testpic_movmag")]
public partial class testpic
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// id picking (punta a tabpick )
    /// </summary>
    [Key]
    public int tp_idpick { get; set; }

    /// <summary>
    /// numero riga del pick (sempre 1 , se non groupage) 1rk  per ogni documento dentro ...
    /// </summary>
    [Key]
    public int tp_rigapick { get; set; }

    /// <summary>
    /// tipo rk picking : P=picking da nota di prelivo R=ricevimento da ordine S=ric. da DDT ric. G=groupage di Note.prel.
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tp_tiporkp { get; set; } = null!;

    /// <summary>
    /// Codice Cliente/fornitore
    /// </summary>
    public int tp_conto { get; set; }

    /// <summary>
    /// Tipo documento (ordine forn, nota di prelievo, ddt ricevuto , ... )
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tp_mxtipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short tp_mxanno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tp_mxserie { get; set; } = null!;

    /// <summary>
    /// Num. documento
    /// </summary>
    public int tp_mxnumdoc { get; set; }

    /// <summary>
    /// Data Documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime tp_datdoc { get; set; }

    /// <summary>
    /// Riferimento  (solo ddt ric. /fatt. imm.ric in scenario 1)
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? tp_riferim { get; set; }

    /// <summary>
    /// Totale Colli (editabile)
    /// </summary>
    public int tp_totcoll { get; set; }

    /// <summary>
    /// Aspetto Est. Beni (editabile)
    /// </summary>
    [StringLength(30)]
    [Unicode(false)]
    public string? tp_aspetto { get; set; }

    /// <summary>
    /// Note
    /// </summary>
    [Unicode(false)]
    public string? tp_note { get; set; }

    /// <summary>
    /// Peso lordo totale(editabile)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tp_peso { get; set; }

    /// <summary>
    /// Tot. peso netto(editabile)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tp_pesonetto { get; set; }

    /// <summary>
    /// Volume mc (editabile)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal tp_totvolume { get; set; }

    /// <summary>
    /// data ora aggiornamento della testata  di testpic
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tp_ultagg { get; set; }

    /// <summary>
    /// vistato &apos; non gestito (non è significativo)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tp_vistato { get; set; } = null!;

    /// <summary>
    /// chiuso
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tp_flchiusa { get; set; } = null!;

    /// <summary>
    /// Nome operatore che gestisce il testpic
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string tp_opnome { get; set; } = null!;

    /// <summary>
    /// Data partita (solo ddt ricevuti e fatt. immediate ricvute ..)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tp_datpar { get; set; }

    /// <summary>
    /// Anno partita (idem cs)
    /// </summary>
    public short tp_annpar { get; set; }

    /// <summary>
    /// Serie partita (idem cs)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string tp_alfpar { get; set; } = null!;

    /// <summary>
    /// Num. partita (idem cs)
    /// </summary>
    public int tp_numpar { get; set; }
}
