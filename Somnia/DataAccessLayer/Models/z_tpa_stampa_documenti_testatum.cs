using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[Keyless]
public partial class z_tpa_stampa_documenti_testatum
{
    [StringLength(30)]
    [Unicode(false)]
    public string? utente { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? nome_societa { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? t_conto { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? t_tipo_doc { get; set; }

    public int? t_anno { get; set; }

    [StringLength(2)]
    [Unicode(false)]
    public string? t_serie { get; set; }

    public int? t_numero_ordine { get; set; }

    [Column(TypeName = "datetime")]
    public DateTime? t_data_ordine { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? t_tipo_bf { get; set; }

    public double? t_cod_pagamento { get; set; }

    [StringLength(3)]
    [Unicode(false)]
    public string? t_porto { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? t_an_descr1 { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? t_an_indir { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? t_an_cap { get; set; }

    [StringLength(50)]
    [Unicode(false)]
    public string? t_an_citta { get; set; }

    [StringLength(20)]
    [Unicode(false)]
    public string? t_an_prov { get; set; }

    [StringLength(10)]
    [Unicode(false)]
    public string? t_an_cod_stato { get; set; }

    [StringLength(30)]
    [Unicode(false)]
    public string? id_doc { get; set; }

    public int? cod_caus_mag { get; set; }

    public double? r_numero_riga { get; set; }
}
