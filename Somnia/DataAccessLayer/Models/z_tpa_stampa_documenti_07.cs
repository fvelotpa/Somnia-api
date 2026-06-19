using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
[Table("z_tpa_stampa_documenti_07")]
public partial class z_tpa_stampa_documenti_07
{
    [StringLength(20)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    public double? conto { get; set; }

    [StringLength(100)]
    [Unicode(false)]
    public string? rag_soc { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? tipo_rk { get; set; }

    public double? anno { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? serie { get; set; }

    public double? numdoc { get; set; }

    public int? reg_iva { get; set; }

    public double? num_prot { get; set; }

    public double? cod_paga { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? descr_paga { get; set; }

    public double? cod_valuta { get; set; }

    public double? tipo_bf { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? descr_tipo_bf { get; set; }

    public double? cod_agente { get; set; }

    public double? cod_controp { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? data_doc { get; set; }

    public double? tot_doc { get; set; }

    public double? cod_ese { get; set; }

    public double? tot_merce { get; set; }

    public double? tot_imposta { get; set; }
}
