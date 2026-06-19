using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_stampa_elenco_odv_pdf")]
public partial class z_tpa_stampa_elenco_odv_pdf
{
    [StringLength(40)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? tipodoc { get; set; }

    public double? anno { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? serie { get; set; }

    public double? numerodoc { get; set; }

    [StringLength(40)]
    [Unicode(false)]
    public string? chiave { get; set; }

    public double? opz1 { get; set; }

    public double? opz2 { get; set; }

    public double? opz3 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? dato1 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? dato2 { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? dato3 { get; set; }
}
