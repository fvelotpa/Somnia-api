using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("ZRD_P_ATE44_3_param_valori")]
public partial class ZRD_P_ATE44_3_param_valori
{
    [StringLength(255)]
    public string codice { get; set; } = null!;

    public int ordine_prove { get; set; }

    public int tipo_prove { get; set; }

    public int lista_param_prova { get; set; }

    [StringLength(255)]
    public string? valore_param_prova { get; set; }

    public int? sorgente { get; set; }
}
