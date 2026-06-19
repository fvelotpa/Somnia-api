using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class Scadenze_Acq_No_Fat_PagCli
{
    [StringLength(12)]
    [Unicode(false)]
    public string? codditt { get; set; }

    public int? conto { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? descr1 { get; set; }

    public int? anno { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? tipork { get; set; }

    [StringLength(1)]
    [Unicode(false)]
    public string? serie { get; set; }

    public int? numdoc { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? DATDOC { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? riferim { get; set; }

    public int? tipobf { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? destpbf { get; set; }

    public int? codpaga { get; set; }

    [StringLength(60)]
    [Unicode(false)]
    public string? despaga { get; set; }

    public double? Imponibile { get; set; }

    public int? numrate { get; set; }

    public int? tb_gioiniz { get; set; }

    public int? tb_gioperi { get; set; }

    public int? decpaga { get; set; }

    public int? mesees1 { get; set; }

    public int? mesees2 { get; set; }

    public int? tb_giofiss { get; set; }

    [StringLength(7)]
    [Unicode(false)]
    public string? mese { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? DATSCAD { get; set; }

    public double? VALSCAD { get; set; }
}
