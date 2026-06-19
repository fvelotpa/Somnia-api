using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tipork", "serie", "numdoc", "anno", "riga")]
[Table("ZRD_AM_MOVDOC")]
public partial class ZRD_AM_MOVDOC
{
    public int ID { get; set; }

    public int IDT { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    [StringLength(2)]
    public string tipork { get; set; } = null!;

    [Key]
    [StringLength(2)]
    public string serie { get; set; } = null!;

    [Key]
    public int numdoc { get; set; }

    [Key]
    public int anno { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime datdoc { get; set; }

    [Key]
    public int riga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? codart { get; set; }

    [StringLength(120)]
    [Unicode(false)]
    public string? descart { get; set; }

    [StringLength(2)]
    public string? unmis { get; set; }

    public double? Qta { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? DaMatricola { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? AMatricola { get; set; }

    public int? DaMag { get; set; }

    [Unicode(false)]
    public string? Note { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(1)]
    public string? din_tipork { get; set; }

    [StringLength(1)]
    public string? din_serie { get; set; }

    public int? din_numdoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? din_datdoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataArrivo { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataRicRiconsegna { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataRip { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? DataRiconsegna { get; set; }

    [StringLength(1)]
    public string? Evaso { get; set; }

    [StringLength(1)]
    public string? dout_tipork { get; set; }

    [StringLength(1)]
    public string? dout_serie { get; set; }

    public int? dout_numdoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? dout_datdoc { get; set; }

    [StringLength(2)]
    public string? pre_tipork { get; set; }

    [StringLength(2)]
    public string? pre_serie { get; set; }

    public int? pre_numdoc { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? pre_datdoc { get; set; }

    [StringLength(1)]
    public string? pre_sino { get; set; }

    [StringLength(1)]
    public string? garanzia { get; set; }

    [Unicode(false)]
    public string? difetto { get; set; }

    [Unicode(false)]
    public string? difetto_ril { get; set; }

    [Unicode(false)]
    public string? desc_rip { get; set; }

    public int? Tempo_Rip { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? tecnico { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? data_ult_agg { get; set; }

    [StringLength(12)]
    [Unicode(false)]
    public string? codditt_ori { get; set; }

    [StringLength(2)]
    public string? tipork_ori { get; set; }

    [StringLength(2)]
    public string? serie_ori { get; set; }

    [StringLength(10)]
    public string? numdoc_ori { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? datdoc_ori { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? codart_ori { get; set; }
}
