using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Righe incassi pagamenti associate e non a scontrini
/// </summary>
[PrimaryKey("mmp_progr", "mmp_riga", "codditt")]
[Table("reincpag")]
public partial class reincpag
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int mmp_progr { get; set; }

    /// <summary>
    /// Riga del progressivo (non del doc.)
    /// </summary>
    [Key]
    public int mmp_riga { get; set; }

    /// <summary>
    /// dare o avere (D/A) D=incasso A=uscita
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mmp_darave { get; set; } = null!;

    /// <summary>
    /// importo
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mmp_importoda { get; set; }

    /// <summary>
    /// tipo entrata uscita ECR (C=contanti A=assegno V=carte di credito B=bancomat F=finaz. Z=altro R=resto)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mmp_tipoentusc { get; set; } = null!;

    /// <summary>
    /// cod. cli/forn o contropartita di costo
    /// </summary>
    public int mmp_conto { get; set; }

    /// <summary>
    /// cambio
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal mmp_cambio { get; set; }

    /// <summary>
    /// valuta
    /// </summary>
    public short mmp_codvalu { get; set; }

    /// <summary>
    /// importo in valuta
    /// </summary>
    [Column(TypeName = "money")]
    public decimal mmp_impvalda { get; set; }

    /// <summary>
    /// note
    /// </summary>
    [Unicode(false)]
    public string? mmp_note { get; set; }

    /// <summary>
    /// Tipo Documento (blank per inc. e pag non contestauli al documento)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mmp_tipork { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    public short mmp_anno { get; set; }

    /// <summary>
    /// Serie documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string mmp_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    public int mmp_numdoc { get; set; }

    /// <summary>
    /// Data operazione/scontrino (data op. per record scollegati da testmag)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime mmp_datsco { get; set; }

    /// <summary>
    /// num. scontrino
    /// </summary>
    public int mmp_numsco { get; set; }

    /// <summary>
    /// Chiusura cassa (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string? mmp_chiusca { get; set; }

    /// <summary>
    /// Data chiusura cassa
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? mmp_datchi { get; set; }

    /// <summary>
    /// Nome operatore (= nome identificativo della cassa)
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string mmp_opnome { get; set; } = null!;

    /// <summary>
    /// Tipo incasso/pag : blank = collegato a testmag,  1=versamenti se 2 = prelievi 3=altri incassi extra 4=altri pag extra doc
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string mmp_tipoip { get; set; } = null!;
}
