using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_02_fabbisogni_dettaglio")]
public partial class z_tpa_02_fabbisogni_dettaglio
{
    [StringLength(30)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? codice { get; set; }

    public int? cod_maga { get; set; }

    public double? quant { get; set; }
}
