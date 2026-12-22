FROM php:8.3-apache

# Instala e habilita suporte pra usar o SQLite
RUN apt-get update && apt-get install -y libsqlite3-dev \
    && docker-php-ext-install pdo_sqlite \
    && apt-get clean \
    && rm -rf /var/lib/apt/lists

# Habilita módulos úteis do Apache
RUN a2enmod rewrite

# Pública
WORKDIR /var/www/html